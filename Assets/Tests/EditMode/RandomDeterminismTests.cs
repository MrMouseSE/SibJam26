using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using GameStartupScripts;
using NUnit.Framework;
using RunScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit checklist §10 "Детерминизм случайности": the game logic takes randomness only from the week seed
    /// (IRandom). The test reads the IL of the runtime assembly and finds every call to UnityEngine.Random and
    /// System.Random: a text search cannot tell `Random.Value()` of PlaceState's own IRandom from UnityEngine.Random.
    /// </summary>
    public class RandomDeterminismTests
    {
        // Cosmetics may use the global random: a sound or a tween does not change the game.
        private static readonly string[] CosmeticNamespaces = { "SoundsComponentsScripts", "TweenScripts", "MainMenuScripts" };

        [Test]
        public void GameLogic_UsesNoUnseededRandom()
        {
            var offenders = RandomCalls()
                .Where(c => !IsCosmetic(c.Owner))
                .Where(c => !(c.Owner == typeof(SeededRandom) && c.Callee.DeclaringType == typeof(Random)))
                .Select(c => $"{c.Owner.FullName}.{c.Method} calls {c.Callee.DeclaringType.FullName}.{c.Callee.Name}")
                .Distinct()
                .ToList();
            Assert.IsEmpty(offenders, "Take randomness from PlaceState.Random (the week seed):\n" + string.Join("\n", offenders));
        }

        [Test]
        public void Scanner_SeesTheAllowedCalls()
        {
            // Without this the first test would also pass if the IL reader found nothing at all.
            var calls = RandomCalls().ToList();
            Assert.IsTrue(calls.Any(c => c.Owner.Name == "AudioContainer" && c.Callee.DeclaringType == typeof(UnityEngine.Random)),
                "UnityEngine.Random.Range in AudioContainer");
            Assert.IsTrue(calls.Any(c => c.Owner == typeof(SeededRandom) && c.Callee.DeclaringType == typeof(Random)),
                "new System.Random(seed) in SeededRandom");
        }

        private static bool IsCosmetic(Type owner) =>
            CosmeticNamespaces.Any(n => owner.Namespace != null && (owner.Namespace == n || owner.Namespace.StartsWith(n + ".")));

        private struct RandomCall
        {
            public Type Owner;       // the outermost declared type: lambdas and async state machines count to their class
            public string Method;
            public MethodBase Callee;
        }

        private static IEnumerable<RandomCall> RandomCalls()
        {
            const BindingFlags all = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static |
                                     BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var type in typeof(GameContext).Assembly.GetTypes())
            {
                var owner = type;
                while (owner.DeclaringType != null) owner = owner.DeclaringType;
                var methods = type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all));
                foreach (var method in methods)
                foreach (var callee in Callees(method))
                {
                    if (callee.DeclaringType == typeof(UnityEngine.Random) || callee.DeclaringType == typeof(Random))
                        yield return new RandomCall { Owner = owner, Method = method.Name, Callee = callee };
                }
            }
        }

        private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(f => (OpCode)f.GetValue(null))
            .ToDictionary(o => o.Value);

        /// <summary>Methods and constructors a method body calls, creates or takes a pointer to.</summary>
        private static IEnumerable<MethodBase> Callees(MethodBase method)
        {
            var il = method.GetMethodBody()?.GetILAsByteArray();
            if (il == null) yield break;
            var typeArgs = method.DeclaringType.IsGenericType ? method.DeclaringType.GetGenericArguments() : null;
            var methodArgs = method.IsGenericMethod ? method.GetGenericArguments() : null;
            var i = 0;
            while (i < il.Length)
            {
                short value = il[i++];
                if (value == 0xFE) value = (short)(0xFE00 | il[i++]);
                var op = OpCodesByValue[value];
                if (op.OperandType == OperandType.InlineMethod)
                {
                    var token = BitConverter.ToInt32(il, i);
                    yield return method.Module.ResolveMethod(token, typeArgs, methodArgs);
                }
                i += OperandSize(op, il, i);
            }
        }

        private static int OperandSize(OpCode op, byte[] il, int at)
        {
            switch (op.OperandType)
            {
                case OperandType.InlineNone: return 0;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar: return 1;
                case OperandType.InlineVar: return 2;
                case OperandType.InlineI8:
                case OperandType.InlineR: return 8;
                case OperandType.InlineSwitch: return 4 + 4 * BitConverter.ToInt32(il, at);
                default: return 4;
            }
        }
    }
}
