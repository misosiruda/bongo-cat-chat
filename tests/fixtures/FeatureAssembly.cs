// Entirely synthetic metadata/IL. No game code, assets, or identifiers.
using System;
using Mono.Cecil;
using Mono.Cecil.Cil;

public static class FeatureAssembly {
    static MethodDefinition Method(TypeDefinition type, string name, TypeReference result) {
        var method = new MethodDefinition(name, MethodAttributes.Public | MethodAttributes.Static, result);
        type.Methods.Add(method); return method;
    }
    static void AddPatBranch(MethodDefinition route, Instruction entry, string mode) {
        var types = route.Module.TypeSystem;
        bool compact = mode.StartsWith("pat_compact", StringComparison.Ordinal);
        int slot = compact ? 0 : (mode == "pat_shift" ? 17 : 10);
        for (int i = 0; i <= slot + 1; i++)
            route.Body.Variables.Add(new VariableDefinition(mode == "pat_type" ? types.Int64 : types.UInt64));
        route.Body.InitLocals = true;
        var parsed = route.Body.Variables[slot];
        var forwarded = route.Body.Variables[mode == "pat_split" ? slot + 1 : slot];
        var parsedType = mode == "pat_parser" ? types.Int64 : types.UInt64;
        var parse = new MethodReference("Parse", parsedType, parsedType);
        parse.Parameters.Add(new ParameterDefinition(types.String));
        var empty = Instruction.Create(OpCodes.Ldc_I4_0);
        var il = route.Body.Instructions;
        il.Add(entry);
        il.Add(Instruction.Create(OpCodes.Call, parse));
        il.Add(compact ? Instruction.Create(OpCodes.Stloc_0) : Instruction.Create(OpCodes.Stloc_S, parsed));
        il.Add(Instruction.Create(OpCodes.Ldloca_S, parsed));
        il.Add(Instruction.Create(OpCodes.Ldind_I8));
        il.Add(Instruction.Create(mode == "pat_branch" ? OpCodes.Brtrue : OpCodes.Brfalse, empty));
        if (compact)
            il.Add(Instruction.Create(mode == "pat_compact_split" ? OpCodes.Ldloc_1 : OpCodes.Ldloc_0));
        else
            il.Add(Instruction.Create(OpCodes.Ldloc, forwarded));
        il.Add(Instruction.Create(OpCodes.Conv_I4));
        il.Add(Instruction.Create(OpCodes.Ret));
        il.Add(empty);
        il.Add(Instruction.Create(OpCodes.Ret));
    }
    public static void Main(string[] args) {
        string mode = args[1];
        using (var assembly = AssemblyDefinition.CreateAssembly(new AssemblyNameDefinition("Fixture", new Version(1, 0)), "Fixture", ModuleKind.Dll)) {
            var module = assembly.MainModule;
            var core = new TypeDefinition("Demo", "Core", TypeAttributes.Public | TypeAttributes.Class, module.TypeSystem.Object);
            module.Types.Add(core);
            if (mode == "metadata") {
                var noise = Method(core, "AddedUnrelatedMethod", module.TypeSystem.Int32);
                noise.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4, 990));
                noise.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            }
            var hidden = new FieldDefinition(mode == "missing" ? "RenamedHidden" : "Hidden", FieldAttributes.Public | FieldAttributes.Static,
                mode == "field_type" ? module.TypeSystem.Int32 : module.TypeSystem.Boolean);
            core.Fields.Add(hidden);
            var writer = Method(core, "SetHidden", module.TypeSystem.Void);
            writer.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4_0));
            writer.Body.Instructions.Add(Instruction.Create(OpCodes.Stsfld, hidden));
            writer.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            if (mode == "writer") {
                var added = Method(core, "NewHiddenWriter", module.TypeSystem.Void);
                added.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4_1));
                added.Body.Instructions.Add(Instruction.Create(OpCodes.Stsfld, hidden));
                added.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            }
            var helper = Method(core, "HiddenHelper", module.TypeSystem.Boolean);
            helper.Body.Instructions.Add(Instruction.Create(OpCodes.Ldsfld, hidden));
            if (mode == "privacy") {
                helper.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4_0));
                helper.Body.Instructions.Add(Instruction.Create(OpCodes.Ceq));
            }
            helper.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var reader = Method(core, "GetHidden", module.TypeSystem.Boolean);
            reader.Body.Instructions.Add(Instruction.Create(OpCodes.Call, helper));
            reader.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var sender = Method(core, "Send", module.TypeSystem.Int32);
            sender.Body.Instructions.Add(Instruction.Create(mode == "channel" ? OpCodes.Ldc_I4_4 : OpCodes.Ldc_I4_3));
            sender.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var unrelated = Method(core, "Chest", module.TypeSystem.Int32);
            unrelated.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4, mode == "unrelated" ? 200 : 100));
            unrelated.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var packet = new TypeDefinition("Demo", "Packet", TypeAttributes.Public | TypeAttributes.Class, module.TypeSystem.Object);
            module.Types.Add(packet);
            packet.Fields.Add(new FieldDefinition("Channel", FieldAttributes.Public, module.TypeSystem.Int32));
            packet.Fields.Add(new FieldDefinition("Message", FieldAttributes.Public, module.TypeSystem.String));
            if (mode == "packet") packet.Fields.Add(new FieldDefinition("Encrypted", FieldAttributes.Public, module.TypeSystem.Boolean));
            var route = Method(core, "Route", module.TypeSystem.Int32);
            route.Parameters.Add(new ParameterDefinition(module.TypeSystem.Int32));
            var chest = Instruction.Create(OpCodes.Ldc_I4, mode == "other_channel" ? 201 : 101);
            var chat = Instruction.Create(OpCodes.Ldc_I4, mode == "route" ? 302 : 301);
            var emote = Instruction.Create(OpCodes.Ldc_I4, 401);
            var pat = Instruction.Create(OpCodes.Ldstr, "456");
            var il = route.Body.Instructions;
            il.Add(Instruction.Create(OpCodes.Ldarg_0)); il.Add(Instruction.Create(OpCodes.Ldc_I4_2));
            il.Add(Instruction.Create(OpCodes.Sub));
            il.Add(Instruction.Create(OpCodes.Switch, new[] { chest, mode == "routing" ? emote : chat, emote,
                chest, emote, chest, mode == "pat_channel" ? emote : pat }));
            il.Add(Instruction.Create(OpCodes.Ldc_I4_M1)); il.Add(Instruction.Create(OpCodes.Ret));
            il.Add(chest);
            if (mode == "other_channel") for (int i = 0; i < 10; i++) il.Add(Instruction.Create(OpCodes.Nop));
            il.Add(Instruction.Create(OpCodes.Ret)); il.Add(chat); il.Add(Instruction.Create(OpCodes.Ret));
            il.Add(emote); il.Add(Instruction.Create(OpCodes.Ret));
            AddPatBranch(route, pat, mode);
            var automation = new TypeDefinition("Demo", "Automation", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(automation);
            var protection = new FieldDefinition("ExcludeFavorites", FieldAttributes.Private, module.TypeSystem.Boolean);
            automation.Fields.Add(protection);
            if (mode == "auto_field") protection.FieldType = module.TypeSystem.Int32;
            var closure = new TypeDefinition("", "<Callback>", TypeAttributes.NestedPrivate, module.TypeSystem.Object);
            automation.NestedTypes.Add(closure);
            var callback = Method(closure, "Result", module.TypeSystem.Int32);
            callback.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4, mode == "auto_callback" ? 2 : 1));
            callback.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var iterator = new TypeDefinition("Demo", "Iterator", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(iterator);
            var ctor = new MethodDefinition(".ctor", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, module.TypeSystem.Void);
            iterator.Methods.Add(ctor); ctor.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var move = new MethodDefinition("MoveNext", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.NewSlot, module.TypeSystem.Boolean);
            iterator.Methods.Add(move);
            move.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4, mode == "auto_virtual" ? 0 : 1));
            move.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var start = Method(automation, "Start", module.TypeSystem.Object);
            start.Body.Instructions.Add(Instruction.Create(OpCodes.Newobj, ctor));
            start.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            var init = new MethodDefinition(".cctor", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, module.TypeSystem.Void);
            iterator.Methods.Add(init);
            init.Body.Instructions.Add(Instruction.Create(OpCodes.Ldc_I4, mode == "auto_initializer" ? 42 : 0));
            init.Body.Instructions.Add(Instruction.Create(OpCodes.Pop)); init.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            if (mode == "auto_external") {
                var scope = new AssemblyNameReference("Unknown", new Version(1, 0));
                module.AssemblyReferences.Add(scope);
                var dependency = new TypeReference("Demo", "Unverified", module, scope);
                start.Body.Instructions.Insert(0, Instruction.Create(OpCodes.Call, new MethodReference("Invoke", module.TypeSystem.Void, dependency)));
            }
            var guard = Method(automation, "Guard", module.TypeSystem.Void);
            var exit = Instruction.Create(OpCodes.Ret);
            guard.Body.Instructions.Add(Instruction.Create(OpCodes.Nop));
            guard.Body.Instructions.Add(Instruction.Create(OpCodes.Leave, exit));
            var handler = Instruction.Create(OpCodes.Pop); guard.Body.Instructions.Add(handler);
            guard.Body.Instructions.Add(Instruction.Create(OpCodes.Leave, exit)); guard.Body.Instructions.Add(exit);
            guard.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch) {
                TryStart = guard.Body.Instructions[0], TryEnd = handler, HandlerStart = handler, HandlerEnd = exit,
                CatchType = new TypeReference("System", mode == "auto_exception" ? "InvalidOperationException" : "Exception", module, module.TypeSystem.Object.Scope)
            });
            assembly.Write(args[0]);
        }
        // Metadata-only framework placeholder: no runtime/game binary is copied.
        using (var dependency = AssemblyDefinition.CreateAssembly(new AssemblyNameDefinition("mscorlib", new Version(4, 0)), "mscorlib", ModuleKind.Dll))
            dependency.Write(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(args[0]), "mscorlib.dll"));
        if (mode == "auto_external")
            using (var dependency = AssemblyDefinition.CreateAssembly(new AssemblyNameDefinition("Unknown", new Version(1, 0)), "Unknown", ModuleKind.Dll))
                dependency.Write(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(args[0]), "Unknown.dll"));
    }
}
