using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Threading.Tasks;
using Microsoft.CodeAnalysis;using Microsoft.CodeAnalysis.CSharp;
class Checker{
 static int Main(string[] a){
  // checker.dll pasta_do_jogo pasta_ref
  var mine=a[0]; var R=Path.GetFullPath(a[1])+"/";
  var dirs=new[]{R+"cs/Runtime",R+"cs/Modules",R+"cs/Editor/Mono",R+"ugui/com.unity.ugui/Runtime",R+"ugui/com.unity.ugui/Editor",R+"gfx/Packages/com.unity.render-pipelines.core/Runtime",R+"gfx/Packages/com.unity.render-pipelines.core/Editor",R+"gfx/Packages/com.unity.render-pipelines.universal/Runtime",R+"gfx/Packages/com.unity.render-pipelines.universal/Editor",R+"input/Packages/com.unity.inputsystem/InputSystem"};
  var sy=new List<string>{"UNITY_EDITOR","UNITY_EDITOR_64","UNITY_EDITOR_WIN","UNITY_STANDALONE","UNITY_STANDALONE_WIN","UNITY_64","ENABLE_INPUT_SYSTEM","ENABLE_MONO","CSHARP_7_3_OR_NEWER","NET_STANDARD_2_1","NET_STANDARD","ENABLE_VR","PACKAGE_UITOOLKIT","PACKAGE_PHYSICS","PACKAGE_ANIMATION","UNITY_INPUT_SYSTEM_PROJECT_WIDE_ACTIONS","UNITY_INPUT_SYSTEM_ENABLE_UI","UNITY_ASSERTIONS","DEBUG","TRACE"};
  foreach(var y in new[]{"5_3","5_4","5_5","5_6","2017_1","2017_2","2017_3","2017_4","2018_1","2018_2","2018_3","2018_4","2019_1","2019_2","2019_3","2019_4","2020_1","2020_2","2020_3","2021_1","2021_2","2021_3","2022_1","2022_2","2022_3","2023_1","2023_2","2023_3","6000_0","6000_1","6000_2","6000_3","6000_4","6000_5","6000_6","6000_7"}) sy.Add($"UNITY_{y}_OR_NEWER");
  sy.Add("UNITY_6000_7");sy.Add("UNITY_6000");
  var po=new CSharpParseOptions(LanguageVersion.Latest,DocumentationMode.None,SourceCodeKind.Regular,sy);
  var pm=new CSharpParseOptions(LanguageVersion.CSharp9,DocumentationMode.None,SourceCodeKind.Regular,sy);
  var files=dirs.Where(Directory.Exists).SelectMany(d=>Directory.EnumerateFiles(d,"*.cs",SearchOption.AllDirectories)).Where(f=>!f.Contains("/Tests/")&&!f.Contains("Samples")&&!f.Contains("~/")).ToArray();
  var my=Directory.EnumerateFiles(mine,"*.cs",SearchOption.AllDirectories).ToArray();
  var trees=files.AsParallel().Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),po,f)).ToList();
  var mt=my.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),pm,f)).ToList();
  // o compilador exige a mesma versao de linguagem: reanalisa os meus so para sintaxe C# 9
  int bad=0; foreach(var t in mt) foreach(var d in t.GetDiagnostics()){Console.WriteLine("SINTAXE "+d);bad++;}
  var mt2=my.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),po,f)).ToList();
  var fx=Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(typeof(object).Assembly.Location),"..")).Last();
  var refs=Directory.GetFiles(fx,"*.dll").Where(f=>{var n=Path.GetFileName(f);return(n.StartsWith("System")||n=="mscorlib.dll"||n=="netstandard.dll"||n.StartsWith("Microsoft."))&&!n.Contains("Native");}).Select(f=>{try{return MetadataReference.CreateFromFile(f);}catch{return null;}}).Where(x=>x!=null).ToList();
  var c=CSharpCompilation.Create("X",trees.Concat(mt2),refs,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,allowUnsafe:true,concurrentBuild:true));
  Console.WriteLine($"arquivos Unity: {files.Length}  meus: {my.Length}");
  foreach(var t in mt2){ var m=c.GetSemanticModel(t); foreach(var d in m.GetDiagnostics().Where(d=>d.Severity>=DiagnosticSeverity.Warning).OrderBy(d=>d.Location.SourceSpan.Start)){ if(d.Id is "CS0649" or "CS0169" or "CS0414" or "CS8632") continue; Console.WriteLine($"{d.Severity} {d.Id} {Path.GetFileName(t.FilePath)}:{d.Location.GetLineSpan().StartLinePosition.Line+1} {d.GetMessage()}"); if(d.Severity==DiagnosticSeverity.Error)bad++; } }
  Console.WriteLine(bad==0?"TIPOS OK":"ERROS: "+bad); return bad==0?0:1; }
}
