using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using System.Text.Json;using UnityEngine;using UnityEditor;using Object=UnityEngine.Object;
public static class Harness{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 public static bool jogando;public static List<MonoBehaviour> vivos=new();public static List<string> problemas=new();public static System.Random dado=new(1);
 static void Chama(object o,string n,params object[] a){var m=o.GetType().GetMethod(n,F);if(m==null||m.GetParameters().Length!=a.Length)return;try{m.Invoke(o,a);}catch(TargetInvocationException e){throw new Exception(o.GetType().Name+"."+n+": "+e.InnerException,e.InnerException);}}
 static void Acorda(MonoBehaviour m){if(!jogando||!Clone.Meu(m.GetType())||m.acordou||m.morto||!m.gameObject.activeInHierarchy)return;m.acordou=true;vivos.Add(m);Chama(m,"Awake");if(m.enabled){m.ativo=true;Chama(m,"OnEnable");}}
 public static void Nasceu(GameObject g){if(jogando)foreach(var m in g.GetComponentsInChildren<MonoBehaviour>(true))Acorda(m);}
 public static void Ativo(GameObject g,bool v){if(!jogando)return;foreach(var m in g.GetComponentsInChildren<MonoBehaviour>(true)){if(!Clone.Meu(m.GetType()))continue;if(v&&m.gameObject.activeInHierarchy){if(!m.acordou)Acorda(m);else if(!m.ativo){m.ativo=true;Chama(m,"OnEnable");}}else if(!v&&m.ativo){m.ativo=false;m.cos.Clear();Chama(m,"OnDisable");}}}
 public static void Fim(Component c){if(jogando&&c is MonoBehaviour m&&m.acordou){if(m.ativo){m.ativo=false;Chama(m,"OnDisable");}Chama(m,"OnDestroy");vivos.Remove(m);}}

 // --- referencias
 static IEnumerable<(string,object)> Refs(Component c){foreach(var f in Clone.Campos(c.GetType())){var v=f.GetValue(c);if(typeof(Object).IsAssignableFrom(f.FieldType))yield return (f.Name,v);else if(v is Array a&&typeof(Object).IsAssignableFrom(a.GetType().GetElementType())){if(a.Length==0)yield return (f.Name+"[vazio]",null);for(int i=0;i<a.Length;i++)yield return (f.Name+"["+i+"]",a.GetValue(i));}}}
 static bool Dentro(object o,HashSet<GameObject> conj){var g=o as GameObject??(o as Component)?.gameObject;return g is not null&&conj.Contains(g);}
 static HashSet<GameObject> Tudo(IEnumerable<GameObject> rs){var h=new HashSet<GameObject>();foreach(var r in rs)foreach(var t in r.GetComponentsInChildren<Transform>(true))h.Add(t.gameObject);return h;}
 public static void Verifica(string onde,IEnumerable<GameObject> raizes){var conj=Tudo(raizes);foreach(var g in conj)foreach(var c in g.comps)foreach(var (n,v) in Refs(c)){string q=onde+": "+g.name+"."+c.GetType().Name+"."+n;var o=v as Object;
   if(o==null){if(Clone.Meu(c.GetType())||c is MeshFilter||c is MeshCollider||c is Renderer||c is UnityEngine.UI.Graphic&&(n is "font" or "sprite" or "texture")&&g.name!="Desmaio")problemas.Add("VAZIO  "+q);continue;}
   if(Dentro(o,conj))continue;var dono=o as GameObject??(o as Component)?.gameObject;if(dono is not null?dono.asset:o.asset)continue;problemas.Add("PERDE  "+q+" -> "+o.name);}}
 public static void SoAssets(GameObject c,string p)=>Verifica("prefab "+p,new[]{c});

 // --- mudancas em copias de prefab que ninguem gravou (no Unity somem ao salvar)
 public static Dictionary<string,object> Foto(Object o){var d=new Dictionary<string,object>();if(o is GameObject g){d["layer"]=g.layer;d["tag"]=g.tag;d["activeSelf"]=g.activeSelf;d["name"]=g.name;}else foreach(var f in Clone.Campos(o.GetType())){var v=f.GetValue(o);d[f.Name]=v is Array a?a.Clone():v;}return d;}
 static bool Igual(object a,object b){if(a is Object x&&x is not null&&b is Object y&&y is not null)return ReferenceEquals(x,y)||ReferenceEquals(x.origem,y);if(a is Array p&&b is Array q){if(p.Length!=q.Length)return false;for(int i=0;i<p.Length;i++)if(!Igual(p.GetValue(i),q.GetValue(i)))return false;return true;}return Equals(a,b);}
 public static void Perdas(string onde,IEnumerable<GameObject> raizes){foreach(var g in Tudo(raizes))foreach(var o in g.comps.Cast<Object>().Append(g)){if(o.origem is null)continue;var agora=Foto(o);var salvo=o.gravado??Foto(o.origem);foreach(var (k,v) in agora)if(!Igual(v,salvo[k]))problemas.Add($"NAO GRAVADO  {onde}: {g.name}.{o.GetType().Name}.{k}");}}

 // --- cena
 static Color[] ambSalvo;static GameObject salva;public static string caminhoCena;
 static GameObject Pacote(IEnumerable<GameObject> rs){Clone.quieto=true;var p=new GameObject("pacote");Clone.quieto=false;foreach(var r in rs){p.transform.kids.Add(r.transform);r.transform.parent_=p.transform;}var c=Clone.Faz(p);foreach(var r in rs)r.transform.parent_=null;return c;}
 public static void SalvaCena(string p){ambSalvo=new[]{RenderSettings.ambientSkyColor,RenderSettings.ambientEquatorColor,RenderSettings.ambientGroundColor};Perdas("cena",Mundo.raizes);Verifica("cena",Mundo.raizes);var d=p.Substring(0,p.LastIndexOf('/'));if(!AssetDatabase.pastas.Contains(d))throw new Exception("pasta nao existe "+d);salva=Pacote(Mundo.raizes.ToArray());caminhoCena=p;Directory.CreateDirectory(d);File.WriteAllText(p,"cena");}
 public static void Abre(int semente){foreach(var m in vivos.ToArray())Fim(m);vivos.Clear();Object.fila.Clear();AudioSource.tocou.Clear();UnityEngine.InputSystem.InputAction.valor.Clear();Physics.ignora.Clear();encostado.Clear();Time.time=0;dado=new(semente);
  if(ambSalvo!=null){RenderSettings.ambientSkyColor=ambSalvo[0];RenderSettings.ambientEquatorColor=ambSalvo[1];RenderSettings.ambientGroundColor=ambSalvo[2];}
  Physics.Mudou();var c=Clone.Faz(salva);Mundo.raizes.Clear();foreach(var k in c.transform.kids){k.parent_=null;Mundo.raizes.Add(k.gameObject);}
  jogando=true;var ms=Mundo.raizes.SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).OrderBy(_=>dado.Next()).ToArray();foreach(var m in ms)Acorda(m);}
 static HashSet<(Collider,Collider)> encostado=new();
 static void Gatilhos(){var ps=Mundo.raizes.SelectMany(g=>g.GetComponentsInChildren<CharacterController>()).ToArray();foreach(var t in Physics.Todos().Where(c=>c.isTrigger).ToArray())foreach(var p in ps){bool toca=Toca(p,(BoxCollider)t,p.radius);if(toca&&encostado.Add((t,p))){foreach(var m in t.gameObject.comps.OfType<MonoBehaviour>().ToArray())Chama(m,"OnTriggerEnter",p);foreach(var m in p.gameObject.comps.OfType<MonoBehaviour>().ToArray())Chama(m,"OnTriggerEnter",t);}else if(!toca)encostado.Remove((t,p));}}
 public static bool Toca(CharacterController p,BoxCollider b,float raio){ // capsula em pe contra caixa (amostra o eixo)
  for(int i=0;i<=8;i++){var w=p.transform.position+p.center+Vector3.up*((p.height/2-p.radius)*(i/4f-1));if(DistCaixa(b,w)<raio)return true;}return false;}
 public static float DistCaixa(BoxCollider b,Vector3 w){var l=b.transform.InverseTransformPoint(w)-b.center;var e=b.size*.5f;return new Vector3(MathF.Max(0,MathF.Abs(l.x)-e.x),MathF.Max(0,MathF.Abs(l.y)-e.y),MathF.Max(0,MathF.Abs(l.z)-e.z)).magnitude;}
 public static void Quadro(){Time.time+=Time.deltaTime;Gatilhos();
  foreach(var m in vivos.ToArray())if(!m.morto&&m.ativo&&!m.comecou){m.comecou=true;Chama(m,"Start");}
  foreach(var m in vivos.ToArray())if(!m.morto&&m.ativo)Chama(m,"Update");
  foreach(var m in vivos.ToArray()){if(m.morto)continue;foreach(var c in m.cos.ToArray())if(!c.parou&&!c.Anda())m.cos.Remove(c);foreach(var i in m.inv.ToArray())if(i.Item2<=Time.time){m.inv.Remove(i);Chama(m,i.Item1);}}
  foreach(var g in Mundo.raizes.ToArray()){foreach(var a in g.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>())a.Avanca();foreach(var a in g.GetComponentsInChildren<Animator>())a.Avanca();}
  foreach(var m in vivos.ToArray())if(!m.morto&&m.ativo)Chama(m,"LateUpdate");
  foreach(var d in Object.depois.Where(d=>Time.time>=d.t).ToArray()){Object.depois.Remove(d);if(!d.o.morto)Object.fila.Add(d.o);}foreach(var o in Object.fila.ToArray())Object.DestroyImmediate(o);Object.fila.Clear();UnityEngine.InputSystem.InputAction.novos.Clear();}

 // --- modelos
 static float Dura(string f){var b=File.ReadAllBytes(f);int i=12,taxa=1;while(true){string id=System.Text.Encoding.ASCII.GetString(b,i,4);int n=BitConverter.ToInt32(b,i+4);if(id=="fmt ")taxa=BitConverter.ToInt32(b,i+16);if(id=="data")return n/(float)taxa;i+=8+n+(n&1);}}
 public static void Carrega(string json,string jogo,string raiz){var db=AssetDatabase.db;db.Clear();AssetDatabase.pastas.Clear();string ac="";foreach(var p in raiz.Split('/')){ac=ac==""?p:ac+"/"+p;AssetDatabase.pastas.Add(ac);}foreach(var p in new[]{"Modelos","Sons","Fontes","Imagens","Scripts","Editor"})AssetDatabase.pastas.Add(raiz+"/"+p);
  db["ProjectSettings/TagManager.asset"]=new TagManager{asset=true};db[raiz+"/Editor/GameAssembler.cs"]=new Object{asset=true,name="GameAssembler"};
  foreach(var f in Directory.GetFiles(jogo+"/Sons","*.wav"))db[raiz+"/Sons/"+Path.GetFileName(f)]=new AudioClip{asset=true,name=Path.GetFileNameWithoutExtension(f),length=Dura(f)};
  foreach(var f in Directory.GetFiles(jogo+"/Fontes","*.ttf"))db[raiz+"/Fontes/"+Path.GetFileName(f)]=new Font{asset=true,name=Path.GetFileNameWithoutExtension(f)};
  if(Directory.Exists(jogo+"/Imagens"))foreach(var f in Directory.GetFiles(jogo+"/Imagens","*.png"))db[raiz+"/Imagens/"+Path.GetFileName(f)]=new Texture2D{asset=true,name=Path.GetFileNameWithoutExtension(f)};
  var mats=new Dictionary<string,Material>();var doc=JsonDocument.Parse(File.ReadAllText(json)).RootElement;
  foreach(var fbx in doc.EnumerateObject()){Clone.quieto=true;var bruto=fbx.Value.EnumerateArray().ToArray();var nos=bruto.Where(n=>!n.TryGetProperty("clipes",out _)).ToArray();var ossos=bruto.Length>nos.Length;if(ossos)ModelImporter.tomadas[raiz+"/Modelos/"+fbx.Name+".fbx"]=bruto.First(n=>n.TryGetProperty("clipes",out _)).GetProperty("clipes").EnumerateArray().Select(c=>(c[0].GetString(),c[1].GetSingle())).ToArray();var r=new GameObject(fbx.Name){asset=true};if(ossos){r.AddComponent<Animator>();foreach(var c in bruto.First(n=>n.TryGetProperty("clipes",out _)).GetProperty("maos").EnumerateObject())Animator.maos[c.Name]=c.Value.EnumerateArray().Select(q=>q.EnumerateArray().Select(v=>v.GetSingle()).ToArray()).ToArray();foreach(var m in new[]{"Mao_E","Mao_D","Cabeca","Pescoco"}){var g=new GameObject(m){asset=true};g.transform.parent_=r.transform;r.transform.kids.Add(g.transform);}}
   foreach(var n in nos){var g=nos.Length==1&&!ossos?r:new GameObject(n.GetProperty("nome").GetString()){asset=true};Vector3 V(string k){var a=n.GetProperty(k);return new(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());}
    if(nos.Length>1||ossos){g.transform.parent_=r.transform;r.transform.kids.Add(g.transform);}g.transform.localPosition=V("pos");Vector3 a=V("min"),b=V("max");
    var me=new Mesh{asset=true,name=n.GetProperty("nome").GetString(),vertexCount=n.GetProperty("verts").GetInt32(),bounds=new Bounds((a+b)*.5f,b-a),arquivo=fbx.Name};Renderer rr;if(ossos){var sk=g.AddComponent<SkinnedMeshRenderer>();sk.sharedMesh=me;rr=sk;}else{g.AddComponent<MeshFilter>().sharedMesh=me;rr=g.AddComponent<MeshRenderer>();}
    rr.mats=n.GetProperty("mats").EnumerateArray().Select(m=>new Material(new Shader{asset=true}){name=m.GetString(),asset=true}).ToArray();}
   Clone.quieto=false;db[raiz+"/Modelos/"+fbx.Name+".fbx"]=r;}}
}
