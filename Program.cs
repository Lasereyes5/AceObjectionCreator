using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

if(args.Length<1)
{
	Console.WriteLine(@"usage:\nAceObjectionCreator [C# script file path]");
	return;
}
string code = File.ReadAllText(args[0]);

// 添加程序集引用和命名空间
var options = ScriptOptions.Default
	.AddReferences(
		typeof(object).Assembly,
		typeof(AceObjectionEngine.ObjectionBuilder).Assembly
	).AddImports(
		"AceObjectionEngine",
		"AceObjectionEngine.Loader.Presets",
		"AceObjectionEngine.Settings",
		"AceObjectionEngine.Engine.Animator"
	)
;

// 执行脚本
var result = await CSharpScript.EvaluateAsync<object>(code, options);
