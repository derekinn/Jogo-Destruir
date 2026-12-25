using System;using System.Collections.Generic;using System.Globalization;using System.IO;using System.Linq;using System.Reflection;using System.Text;using UnityEngine;using UnityEngine.UI;using UnityEngine.InputSystem;using UnityEditor;using Object=UnityEngine.Object;
static partial class Teste{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static;static int falhas;
 static void Ok(bool c,string m){if(!c)falhas++;Console.WriteLine((c?"  ok    ":"  FALHA ")+m);}
 static T Campo<T>(object o,string n)=>(T)o.GetType().GetField(n,F).GetValue(o);
 static void Poe(object o,string n,object v)=>o.GetType().GetField(n,F).SetValue(o,v);
 static T Um<T>()where T:Component=>Mundo.raizes.SelectMany(g=>g.GetComponentsInChildren<T>(true)).First();
 static List<T> Todos<T>()where T:Component=>Mundo.raizes.SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToList();
 static void Monta(){Harness.jogando=false;var t=typeof(GameAssembler);try{t.GetMethod("Build",F).Invoke(null,null);}catch(TargetInvocationException e){throw new Exception("montador: "+e.InnerException);}}
 static string Texto(string campo)=>Campo<UnityEngine.UI.Text>(Um<GameHud>(),campo).text;

 // ---------- andar: mapa de 10 cm; cada solido conta as celulas que bloqueia
 const float P=.1f;const int GX=320,GZ=240,OX=160,OZ=170;static int[,] bloq;static Dictionary<BoxCollider,List<(int,int)>> cel;static int verMapa=-1;static HashSet<(int,int)> area;static (int,int) origem;
 static (int,int) Cel(Vector3 p)=>((int)MathF.Round(p.x/P),(int)MathF.Round(p.z/P));
 static HashSet<(int,int)> Alcance(PlayerController pc){var cc=pc.GetComponent<CharacterController>();var ini=Cel(pc.transform.position);if(bloq!=null&&verMapa==Physics.versao&&area!=null&&area.Contains(ini))return area;
  if(bloq==null){bloq=new int[GX,GZ];cel=new();}
  var agora=Physics.Todos().OfType<BoxCollider>().Where(b=>!b.isTrigger&&b.gameObject.layer!=GameLayers.Debris&&b.gameObject.layer!=GameLayers.Player&&b.name!="Piso"&&b.name!="Teto").ToHashSet();
  foreach(var b in cel.Keys.Where(b=>!agora.Contains(b)||b.name=="Porta_folha").ToArray()){foreach(var (i,j) in cel[b])bloq[i+OX,j+OZ]--;cel.Remove(b);}
  var guarda=pc.transform.position;foreach(var b in agora)if(!cel.ContainsKey(b)){var l=new List<(int,int)>();var bb=b.bounds;for(int i=(int)((bb.center.x-bb.extents.x-.6f)/P);i<=(bb.center.x+bb.extents.x+.6f)/P;i++)for(int j=(int)((bb.center.z-bb.extents.z-.6f)/P);j<=(bb.center.z+bb.extents.z+.6f)/P;j++){if(i<=-OX||i>=GX-OX||j<=-OZ||j>=GZ-OZ)continue;pc.transform.position=new Vector3(i*P,.02f,j*P);if(Harness.Toca(cc,b,.48f)){l.Add((i,j));bloq[i+OX,j+OZ]++;}}cel[b]=l;}
  pc.transform.position=guarda;verMapa=Physics.versao;var v=new HashSet<(int,int)>{ini};var q=new Queue<(int,int)>();q.Enqueue(ini);
  while(q.Count>0){var (i,j)=q.Dequeue();foreach(var c in new[]{(i+1,j),(i-1,j),(i,j+1),(i,j-1)})if(bloq[c.Item1+OX,c.Item2+OZ]==0&&v.Add(c))q.Enqueue(c);}
  return area=v;}
 static void ZeraMapa(){bloq=null;cel=null;area=null;verMapa=-1;}
 // de onde da para acertar o alvo; devolve quantos pontos do chao servem
 static int Mira(PlayerController pc,Breakable alvo,HashSet<(int,int)> area,out Vector3 pos,out Vector3 dir,bool primeiro=false){pos=dir=default;int n=0;var at=pc.GetComponent<PlayerAttack>();float R=Campo<float>(at,"reach"),r=Campo<float>(at,"radius");
  var todos=Physics.Todos();var cx=alvo.GetComponents<BoxCollider>();var meio=cx[0].bounds.center;Physics.cache=todos.Where(c=>(c is BoxCollider||c is CapsuleCollider)&&!c.isTrigger&&(c.bounds.center-meio).magnitude<R+2.2f+c.bounds.extents.magnitude).ToList();
  try{var pts=area.Where(q=>{float dx=q.Item1*P-meio.x,dz=q.Item2*P-meio.z;return dx*dx+dz*dz<(R+1.5f)*(R+1.5f);});var pe=pc.transform.position;pts=pts.OrderBy(q=>{float dx=q.Item1*P-pe.x,dz=q.Item2*P-pe.z;return dx*dx+dz*dz;});
   foreach(var (i,j) in pts){var o=new Vector3(i*P,1.65f,j*P);bool serve=false;foreach(var c in cx)foreach(var fx in new[]{0f,-.35f,.35f})foreach(var fy in new[]{.2f,.45f,-.2f})foreach(var fz in new[]{0f,-.35f,.35f}){var p=c.transform.TransformPoint(c.center+new Vector3(c.size.x*fx,c.size.y*fy,c.size.z*fz));if((p-o).magnitude>R+.9f)continue;var d=(p-o).normalized;if(MathF.Abs(MathF.Asin(d.y))*57.3f>84)continue;
     if(Physics.SphereCast(o,r,d,out var h,R,GameLayers.HittableMask,QueryTriggerInteraction.Ignore)&&h.collider.GetComponentInParent<Breakable>()==alvo){serve=true;if(n==0){pos=new Vector3(o.x,0,o.z);dir=d;}goto fim;}}
    fim:if(serve){n++;if(primeiro)return n;}}}finally{Physics.cache=todos;}return n;}
 static void Olha(PlayerController pc,Vector3 pos,Vector3 dir){pc.transform.position=pos;pc.transform.rotation=Quaternion.Euler(0,MathF.Atan2(dir.x,dir.z)*57.29578f,0);Poe(pc,"pitch",-MathF.Asin(dir.y)*57.29578f);}

 static string Onde(Component c)=>c.name+"/"+(c.transform.parent==null?"":c.transform.parent.name);
 // joga como uma pessoa: quebra o que alcanca, pega ferramenta e chave quando da, e so para quando nao sobra nada
 static void Partida(int semente,bool detalhe){ZeraMapa();
  Harness.Abre(semente);var g=Um<GameManager>();var pc=Um<PlayerController>();var at=Um<PlayerAttack>();var hud=Um<GameHud>();var avisos=new List<string>();string ultimo="";float t0=0;
  void Q(){Harness.Quadro();var m=Campo<GameObject>(hud,"messageBox").activeSelf?Texto("messageText"):"";if(m!=ultimo){ultimo=m;if(m!="")avisos.Add($"{Time.time-t0,4:F0}s {m}");}}
  Q();
  if(detalhe){Console.WriteLine($"inicio: {g.Total} objetos | {Texto("damageText")} | {Texto("raiseText")} | {Texto("vitalsText")} | {Texto("remainingText")}");foreach(var gr in Todos<Breakable>().GroupBy(b=>b.name).OrderBy(x=>x.Key))Console.Write($"  {gr.Key}×{gr.Count()}");Console.WriteLine();
   int soma=Todos<Breakable>().Sum(b=>b.Price);Console.WriteLine($"  valor total R$ {soma:N0} = {GameHud.Compare(soma,500)}");var a0=Alcance(pc);Console.WriteLine($"  area livre no comeco {a0.Count*P*P:F0} m2");
   Ok(Campo<GameObject>(hud,"hint").activeSelf&&!Papel().activeSelf&&Campo<GameObject>(hud,"messageBox").activeSelf,"dica e objetivo na tela");Ok(g.VitalsTotal==3,"tres pontos vitais ligados");
   bool Vai(float x,float z)=>a0.Contains(Cel(new Vector3(x,0,z)));Ok(Vai(2.5f,-6)&&Vai(10.5f,-9.5f)&&!Vai(0,-3)&&!Vai(-10,-3.5f)&&!Vai(10,-3)&&!Vai(-10,-8.8f)&&!Vai(-4,-9),"no comeco: recepcao, corredor e copa livres; o resto fechado");}
  int golpes=0,travas=0,voltas=0;at.Swung+=_=>golpes++;at.Blocked+=_=>travas++;var marcos=new List<string>();int fora=0;
  bool Ir(Vector3 p,float raio){var ar=Alcance(pc);var c=ar.OrderBy(q=>{float dx=q.Item1*P-p.x,dz=q.Item2*P-p.z;return dx*dx+dz*dz;}).First();var d=new Vector3(c.Item1*P,0,c.Item2*P);if((new Vector3(d.x-p.x,0,d.z-p.z)).magnitude>raio)return false;pc.transform.position=d;for(int i=0;i<4;i++)Q();return true;}
  while(g.State!=GameState.Won||g.Remaining>0){if(g.State==GameState.Fighting){var lu=Briga("comum");marcos.Add($"luta: {lu}");if(g.State==GameState.Fighting){Ok(false,"luta sem fim");break;}continue;}
   foreach(var k in Todos<KeyPickup>().Where(k=>k.gameObject.activeInHierarchy))if(Ir(k.transform.position,1.1f)){marcos.Add($"chave em {k.transform.position}");}
   foreach(var p in Todos<Pickup>())if(Ir(p.transform.position+p.transform.forward*.6f,.6f))marcos.Add("pegou "+at.Current);
   var ld=Um<LockedDoor>();if(Campo<bool>(ld,"unlocked")&&!Campo<bool>(ld,"open")&&Ir(ld.transform.position+new Vector3(0,0,1),.6f)){for(int i=0;i<60;i++)Q();ZeraMapa();marcos.Add("almoxarifado aberto");}
   var ar=Alcance(pc);Breakable alvo=null;Vector3 bp=default,bd=default;foreach(var b in Todos<Breakable>().Where(b=>b.MinTool<=at.Current&&!b.IsBroken&&!b.Locked).OrderBy(b=>(b.transform.position-pc.transform.position).magnitude)){if(Mira(pc,b,ar,out bp,out bd,true)==0)continue;alvo=b;break;}
   if(alvo==null&&g.State==GameState.Defending){var du=Duelo(true);marcos.Add($"duelo: {du}");continue;}if(alvo==null){Ok(false,$"travou com {g.Remaining} objetos: "+string.Join(", ",Todos<Breakable>().Take(12).Select(Onde)));break;}
   Olha(pc,bp,bd);InputAction.valor["Bater"]=true;Guarda();int lim=0;bool vital=alvo.name is "Servidor" or "Gerador" or "Cofre";var nome=alvo.name;int res=Campo<int>(alvo,"toughness"),semEfeito=0;while(!alvo.morto&&lim++<2400){Q();if(alvo.morto)break;int r2=Campo<int>(alvo,"toughness");if(r2!=res){res=r2;semEfeito=0;}else if(++semEfeito>120){semEfeito=0;voltas++;if(Mira(pc,alvo,Alcance(pc),out bp,out bd,true)>0)Olha(pc,bp,bd);}}InputAction.valor["Bater"]=false;
   if(lim>=2400){Ok(false,"nao quebrou "+Onde(alvo));break;}if(vital||nome.StartsWith("Porta_")||nome=="Grade")marcos.Add($"{nome} ({Time.time-t0:F0}s)");}
  for(int i=0;i<240;i++)Q();if(detalhe){Console.WriteLine($"fim: {golpes} golpes | {Texto("damageText")} | {Texto("raiseText")} | {Texto("vitalsText")} | {Texto("remainingText")}");Console.WriteLine("  caminho: "+string.Join(" > ",marcos));foreach(var a in avisos)Console.WriteLine("  aviso "+a);Console.WriteLine("  final: "+Campo<Text>(Um<VictoryScreen>(),"damageText").text+" | "+Campo<Text>(Um<VictoryScreen>(),"raiseText").text);}
  Ok(g.State==GameState.Won&&g.Remaining==0&&fora==0,$"semente {semente}: empresa inteira no chao, R$ {g.Damage:N0}, {golpes} golpes, deu a volta no chefe {voltas}x");
  Ok(AudioSource.tocou.GetValueOrDefault("sala_destruida")==1&&AudioSource.tocou.GetValueOrDefault("carimbo")==1,"tela final uma vez so");
  Ok(Marcas(Um<Minimap>()).Count==0&&Campo<UnityEngine.UI.RawImage[]>(Um<Minimap>(),"vitalIcons").All(i=>i.texture.name=="Mapa_destruido"),"mapa vazio e tres X no fim");
  Ok(Todos<Rigidbody>().Where(r=>r.name is "Caneca" or "Papeis").All(r=>!r.isKinematic),"enfeites todos soltos");
  if(detalhe){InputAction.novos.Add("Recomeçar");Harness.Quadro();Ok(UnityEngine.SceneManagement.SceneManager.recargas==1,"R recarrega a cena");}
 }
 // so o caminho principal: as portas certas na ordem certa
 static void Historia(){ZeraMapa();Harness.Abre(40);Harness.Quadro();var g=Um<GameManager>();var pc=Um<PlayerController>();var at=Um<PlayerAttack>();var hud=Um<GameHud>();Breakable A(string n)=>Todos<Breakable>().First(b=>b.name==n);string Av()=>Campo<GameObject>(hud,"messageBox").activeSelf?Texto("messageText"):"(nada)";
  void Bate(Breakable b,int n){Mira(pc,b,Alcance(pc),out var p,out var d,true);Olha(pc,p,d);InputAction.valor["Bater"]=true;for(int i=0;i<n*50&&!b.morto;i++)Harness.Quadro();InputAction.valor["Bater"]=false;}
  void Vai(float x,float z,int n=4){pc.transform.position=new Vector3(x,0,z);for(int i=0;i<n;i++)Harness.Quadro();}
  Bate(A("Porta_vidro"),2);Ok(!A("Porta_vidro").IsBroken&&Av()=="Isso só quebra com o extintor","mao no vidro: "+Av());
  Vai(-4,-6.4f);Ok(Av().StartsWith("Trancada")&&AudioSource.tocou.GetValueOrDefault("porta_trancada")==1,"almoxarifado sem chave: "+Av());
  Bate(A("Grade"),2);Ok(Av()=="Isso só quebra com a marreta","mao na grade: "+Av());
  Vai(0,-5.6f);Bate(A("Porta_madeira"),9);Ok(Todos<Breakable>().All(b=>b.name!="Porta_madeira"),"porta do administrativo cai na mao");
  Vai(1.55f,3.4f);Ok(at.Current==Tool.Extinguisher,"extintor: "+Av());
  int n=0;foreach(var b in Todos<Breakable>().Where(b=>b.name is "Mesa" or "Escrivaninha").ToArray()){if(n==2)Ok(!Todos<KeyPickup>().Any(k=>k.gameObject.activeInHierarchy),"duas mesas ainda nao soltam a chave");if(n==3)break;Quebra(b);Harness.Quadro();n++;}
  var ch=Todos<KeyPickup>().First();Ok(ch.gameObject.activeInHierarchy,"terceira mesa solta a chave: "+Av());var cp=ch.transform.position;Vai(cp.x,cp.z);Ok(Todos<KeyPickup>().Count==0,"pega a chave: "+Av());
  Vai(-4,-5.2f);Vai(-4,-6.4f,80);var ld=Um<LockedDoor>();var fe=Campo<Transform>(ld,"leftLeaf");Ok(Campo<bool>(ld,"open")&&AudioSource.tocou.GetValueOrDefault("porta_abre")==1,"porta abre com a chave");var pt=fe.TransformPoint(new Vector3(-.65f,1,0));Ok(pt.z<-8.1f,$"folha abriu para dentro, ponta em {pt}");
  ZeraMapa();Ok(Alcance(pc).Contains(Cel(new Vector3(-4,0,-9))),"da para entrar no almoxarifado");Vai(-4,-13.6f);Ok(at.Current==Tool.Sledgehammer,"marreta: "+Av());
  Bate(A("Porta_vidro"),9);Bate(A("Servidor"),30);Ok(g.VitalsDown==1&&g.State==GameState.Exploring,"servidor caiu: "+Av());Bate(A("Grade"),9);Bate(A("Gerador"),30);Ok(g.VitalsDown==2&&g.State==GameState.Defending,"gerador caiu: "+Av());
  Bate(A("Porta_aco"),12);{int t0=Campo<int>(A("Cofre"),"toughness");Bate(A("Cofre"),3);Ok(Campo<int>(A("Cofre"),"toughness")==t0&&Av()=="Blindado: derrube o chefe primeiro","cofre blindado antes de o chefe chegar: "+Av());}var du=Duelo(true);bool lu=g.State==GameState.Fighting;var br=Briga("comum");for(int i=0;i<240;i++)Harness.Quadro();Ok(lu&&g.State==GameState.Won&&Papel().activeSelf,$"cofre caiu no duelo ({du}), chefe caiu na luta ({br})");}
 static void Apoio(){Harness.Abre(31);Harness.Quadro();void Espera(float s){for(int i=0;i<s*60;i++)Harness.Quadro();}Breakable A(string n,string p)=>Todos<Breakable>().First(b=>b.name==n&&b.transform.parent.name==p);
  List<Rigidbody> Cacos(string n)=>Todos<Debris>().Where(d=>d.name.StartsWith(n)).SelectMany(d=>d.GetComponentsInChildren<Rigidbody>()).ToList();
  Quebra(A("Computador","Mesa 3"));Quebra(A("Telefone","Mesa 1"));Espera(5);Ok(Cacos("Computador").All(r=>r.isKinematic)&&Cacos("Telefone").All(r=>r.isKinematic),"cacos param depois de 4 s");
  Quebra(A("Mesa","Mesa 3"));Ok(Cacos("Computador").All(r=>!r.isKinematic),"mesa quebrou: cacos do computador voltam a cair");Ok(Cacos("Telefone_quebrado").Count(r=>r.isKinematic)==5,"cacos de outra mesa continuam parados");
  Espera(3);Ok(Cacos("Computador").All(r=>!r.isKinematic),"ainda caindo 3 s depois");Espera(1.5f);Ok(Cacos("Computador").All(r=>r.isKinematic),"param de novo");
  Quebra(A("Computador","Mesa 2"));Espera(3.5f);Quebra(A("Mesa","Mesa 2"));Espera(1);Ok(Todos<Debris>().Where(d=>d.name.StartsWith("Computador")).Last().GetComponentsInChildren<Rigidbody>().All(r=>!r.isKinematic),"mesa quebrada no meio do tempo nao congela caco no ar");}
 // ---------- chefe: anda pela empresa. A folga e medida contra os colisores de verdade, nao contra os buracos do chao
 static List<(BoxCollider c,Vector3 m,float r)> solidos;static int verSol=-1;
 static float Folga(Transform b,out string quem){float m=9;quem="";var o=b.position;if(verSol!=Physics.versao){verSol=Physics.versao;solidos=Physics.Todos().OfType<BoxCollider>().Where(c=>!c.isTrigger&&c.gameObject.layer!=GameLayers.Debris&&c.gameObject.layer!=GameLayers.Player&&c.name!="Piso"&&c.name!="Teto").Select(c=>(c,c.transform.TransformPoint(c.center),c.size.magnitude/2)).ToList();}
  foreach(var (c,w,r) in solidos){float dx=w.x-o.x,dz=w.z-o.z;if(MathF.Sqrt(dx*dx+dz*dz)-r>1.2f)continue;for(float y=.15f;y<1.9f;y+=.25f){float d=Harness.DistCaixa(c,new Vector3(o.x,y,o.z));if(d<m){m=d;quem=c.name;}}}return m;}
 static void Chefe(string parte=""){if(parte=="passeio"){Passeio();return;}string[] nomes={"Servidor","Gerador","Cofre"},portas={"Porta_vidro","Grade","Porta_aco"};int[] socos={1,2,3};
  for(int ult=0;ult<3;ult++)if(parte==""||parte==ult.ToString())foreach(bool inteira in new[]{true,false}){ZeraMapa();Harness.Abre(60+ult);Harness.Quadro();var g=Um<GameManager>();var bb=Um<BossBrain>();var b=bb.transform;var ag=bb.GetComponent<UnityEngine.AI.NavMeshAgent>();var an=Campo<Animator>(bb,"animator");var el=Um<Elevator>();var pc=Um<PlayerController>();
   Breakable A(string n)=>Todos<Breakable>().FirstOrDefault(x=>x.name==n);string cen=$"{nomes[ult]}, porta {(inteira?"inteira":"no chao")}";pc.transform.position=new Vector3(4.6f,0,-9.4f);
   for(int i=0;i<3;i++)if((i!=ult||!inteira))Quebra(A(portas[i]));for(int i=0;i<90;i++)Harness.Quadro();var ini=b.position;var fe=Campo<Transform>(el,"leftLeaf");var fd=Campo<Transform>(el,"rightLeaf");float fz=fe.position.z,dz=fd.position.z;
   int q=0;foreach(var i in new[]{0,1,2}.Where(i=>i!=ult)){Quebra(A(nomes[i]));if(q++==0){for(int k=0;k<200;k++)Harness.Quadro();if(ini!=b.position||an.estado!="Parado"||fe.position.z!=fz)Ok(false,cen+": saiu antes da hora");}}
   var post=Campo<GuardPost[]>(bb,"posts")[ult];float min=9,aberto=0,t=0,escorrega=0,sobe=0;string em="";bool atravessa=false;Vector3 ant=b.position;float andou=0;var alvo=post.transform.position;int quadros=0;
   while(quadros++<60*60){Harness.Quadro();t+=Time.deltaTime;aberto=MathF.Max(aberto,(dz>fz?1:-1)*(fd.position.z-fe.position.z)-MathF.Abs(dz-fz));sobe=MathF.Max(sobe,MathF.Abs(b.position.y));
    if(ag.enabled){float f=Folga(b,out var qm);if(f<min){min=f;em=$"{qm} em {b.position}";}if(!NavOk(b.position))atravessa=true;}
    {float dv=(b.position-ant).magnitude,ps=an.estado=="Andar"?an.speed*1.9f*Time.deltaTime:0;andou+=dv;escorrega+=MathF.Abs(ps-dv);ant=b.position;}
    if(ag.enabled&&(b.position-alvo).magnitude<.15f&&ag.velocity.magnitude<.01f)break;}
   int n=an.historia.Count(h=>h.Item2=="Socar");for(int i=0;i<90;i++)Harness.Quadro();
   Ok((b.position-alvo).magnitude<.15f,$"{cen}: chega em {t:F1} s, {n} soco(s)");
   Ok(min>=.35f&&!atravessa,$"  nao encosta em parede nem movel: menor folga {min:F2} m ({em})");
   Ok(n==(inteira?socos[ult]:0)&&A(portas[ult])==null,"  porta: "+(inteira?"arromba com "+n:"ja estava aberta"));
   Ok(aberto>1.3f&&MathF.Abs(fe.position.z-fz)<.001f&&MathF.Abs(fd.position.z-dz)<.001f,$"  elevador abre {aberto:F2} m e fecha depois");
   Ok(escorrega<andou*.05f&&sobe<.001f,$"  passo no ritmo: o pe escorrega {escorrega*100:F0} cm em {andou:F1} m, e fica no chao");
   var olha=pc.transform.position-b.position;olha.y=0;Ok(Vector3.Dot(b.forward,olha.normalized)>.99f&&an.estado=="Parado","  de guarda, virado para o jogador");
   // a frente do ponto vital continua livre para bater
   ZeraMapa();pc.transform.position=post.DoorSpot;at_=Um<PlayerAttack>();var ve=A(nomes[ult]);int livre=Mira(pc,ve,Alcance(pc),out var mp,out var md);Ok(livre>25,$"  da para bater no {nomes[ult]} com ele do lado ({livre} lugares)");
   Quebra(ve);Harness.Quadro();bool lu=g.State==GameState.Fighting;int gol=Derrota(Um<BossHealth>());for(int i=0;i<120;i++)Harness.Quadro();Ok(lu&&gol==25&&g.State==GameState.Won&&an.estado=="Cair"&&an.tempo>1&&ag.velocity.magnitude==0&&!b.GetComponent<CapsuleCollider>().enabled,"  terceiro ponto vital cai, vem a luta, e com 25 golpes ele cai");}
  if(parte!=""&&parte!="extra")return;
  // no caminho: para na frente do jogador e segue quando ele sai
  {Harness.Abre(70);Harness.Quadro();var bb=Um<BossBrain>();var b=bb.transform;var an=Campo<Animator>(bb,"animator");var pc=Um<PlayerController>();pc.transform.position=new Vector3(6f,0,-6.1f);Quebra(Todos<Breakable>().First(x=>x.name=="Gerador"));Quebra(Todos<Breakable>().First(x=>x.name=="Cofre"));float perto=9;for(int i=0;i<60*9;i++){Harness.Quadro();perto=MathF.Min(perto,(b.position-pc.transform.position).magnitude);}
   var parou=b.position;Ok(perto>.75f&&perto<1.3f&&an.estado is "Parado" or "Socar"&&Um<PlayerHealth>().Health is >0 and <100&&Um<PlayerHealth>().Health%25==0,$"jogador no corredor: ele para a {perto:F2} m e soca ({an.estado}, vida {Um<PlayerHealth>().Health})");pc.transform.position=new Vector3(2.5f,0,-9f);for(int i=0;i<60*3;i++)Harness.Quadro();Ok((b.position-parou).magnitude>3,"jogador sai da frente e ele segue");}
  if(parte=="")Passeio();}
 // ---------- chegada: luz, sirene, falas e elevador, nas seis ordens de destruir os pontos vitais
 static readonly string[] Pontos={"Servidor","Gerador","Cofre"};const string Ameaca="Isso vai sair do seu salário!",Pedido="Tá bom, a gente conversa sobre o aumento!\nSó não encosta no último!";
 static void Chegada(string parte){var ref_=new Dictionary<string,Color>();foreach(var n in new[]{"FFF1D6_luz","FF3B28_luz"})ref_[n]=((Material)AssetDatabase.db[Raiz+"/Materiais/"+n+".mat"]).GetColor("_EmissionColor");
  Breakable A(string n)=>Todos<Breakable>().FirstOrDefault(x=>x.name==n);
  GameManager g=null;OfficeAlarm al=null;BossBrain bb=null;Light[] lamp=null,verm=null;AudioSource siren=null,boca=null;GameObject fala=null,aviso=null;Text tf=null,quem=null;Minimap mm=null;RawImage ic=null;PlayerController pc=null;Elevator el=null;Transform folha=null;float fz=0;
  void Abre(int s){ZeraMapa();Harness.Abre(s);Harness.Quadro();g=Um<GameManager>();al=Um<OfficeAlarm>();bb=Um<BossBrain>();lamp=Campo<Light[]>(al,"lamps");verm=Campo<Light[]>(al,"beacons");siren=Campo<AudioSource>(al,"siren");boca=Campo<AudioSource>(Um<BossVoice>(),"mouth");var h=Um<GameHud>();fala=Campo<GameObject>(h,"speech");aviso=Campo<GameObject>(h,"messageBox");tf=Campo<Text>(h,"speechText");quem=Campo<Text>(h,"speakerText");mm=Um<Minimap>();ic=Campo<RawImage>(mm,"bossIcon");pc=Um<PlayerController>();el=Um<Elevator>();folha=Campo<Transform>(el,"leftLeaf");fz=folha.position.z;foreach(var p in new[]{"Porta_vidro","Grade","Porta_aco"})Quebra(A(p));pc.transform.position=new Vector3(4.6f,0,-9.4f);for(int i=0;i<30;i++)Harness.Quadro();}
  float Nivel()=>lamp[0].intensity/1.6f;float Amb()=>RenderSettings.ambientSkyColor.linear.r;bool Originais()=>ref_.All(k=>{var c=((Material)AssetDatabase.db[Raiz+"/Materiais/"+k.Key+".mat"]).GetColor("_EmissionColor");return c.r==k.Value.r&&c.g==k.Value.g&&c.b==k.Value.b;});
  // piscadas: quantas vezes a luz cai pela metade, na pior janela de um segundo
  (float min,int pisca,float tSirene,float tFimSirene,float tFala,float tFimFala,float tInteira,string texto,string nome,bool junto,float tPorta,float tIcone) Olha_(int quadros,Action cada=null){float t0=Time.time,min=9,s0=-1,s1=-1,f0=-1,f1=-1,ti=-1,tp=-1,tc=-1;var quedas=new List<float>();bool alto=true,junto=false;string tx="",nm="";
   for(int i=0;i<quadros;i++){Harness.Quadro();float t=Time.time-t0,n=Nivel();min=MathF.Min(min,n);if(alto&&n<.3f){quedas.Add(t);alto=false;}if(n>.45f)alto=true;if(siren.isPlaying){if(s0<0)s0=t;s1=t;}
    if(fala.activeInHierarchy){if(f0<0)f0=t;f1=t;if(tf.text.Length>tx.Length){tx=tf.text;ti=t;}nm=quem.text;if(siren.isPlaying||aviso.activeInHierarchy)junto=true;}if(tp<0&&MathF.Abs(folha.position.z-fz)>.001f)tp=t;if(tc<0&&ic.gameObject.activeInHierarchy)tc=t;cada?.Invoke();}
   int pior=0;foreach(var q in quedas)pior=Math.Max(pior,quedas.Count(x=>x>=q&&x<q+1));return (min,pior,s0,s1,f0,f1,ti,tx,nm,junto,tp,tc);}
  if(parte!="extra"){int a=int.Parse(parte);foreach(int b in new[]{0,1,2}.Where(x=>x!=a)){int c=3-a-b;string cen=$"{Pontos[a]}, {Pontos[b]} e {Pontos[c]}";Abre(90+a*3+b);
    var amb0=Amb();Ok(lamp.Length==Todos<Light>().Count(l=>l.type==LightType.Point&&l.name!="Luz do tiro")-9&&lamp.All(l=>l.intensity==1.6f)&&verm.Length==9&&verm.All(l=>!l.enabled)&&!siren.isPlaying&&!boca.isPlaying&&!fala.activeInHierarchy&&!ic.gameObject.activeInHierarchy,$"{cen}: tudo calmo antes ({lamp.Length} luminarias, {verm.Length} sirenes)");
    Quebra(A(Pontos[a]));var ini=bb.transform.position;var r=Olha_(60*11);
    Ok(r.min<.1f&&r.pisca<=2&&MathF.Abs(Nivel()-.8f)<.001f&&Amb()<amb0*.95f,$"  1o ponto: a luz falha (chega a {r.min*100:F0}%, {r.pisca} piscadas por segundo no maximo) e volta a 80%");
    Ok(r.tSirene>1.7f&&r.tSirene<2f&&r.tFimSirene<5.3f&&verm.All(l=>l.enabled),$"  sirene de {r.tSirene:F1} a {r.tFimSirene:F1} s, luzes vermelhas ligadas");
    Ok(r.texto==Ameaca&&r.nome=="CHEFE, NO ALTO-FALANTE"&&!r.junto&&r.tFala>r.tFimSirene&&r.tFimFala-r.tInteira>1.5f&&!fala.activeInHierarchy,$"  ameaca de {r.tFala:F1} a {r.tFimFala:F1} s, inteira na tela por {r.tFimFala-r.tInteira:F1} s, sem sirene nem aviso em cima");
    Ok(r.tPorta<0&&r.tIcone<0&&bb.transform.position==ini,"  o chefe ainda nao desceu, e nao aparece no mapa");
    float erro=0;Quebra(A(Pontos[b]));var ve=A(Pontos[c]);r=Olha_(60*12,()=>{if(ic.gameObject.activeInHierarchy)erro=MathF.Max(erro,(ic.rectTransform.anchoredPosition-NaTela(mm,bb.transform.position)).magnitude);});
    Ok(r.min<.1f&&r.pisca<=2&&MathF.Abs(Nivel()-.62f)<.001f&&r.tSirene<0,"  2o ponto: a luz falha de novo e volta a 62%, sem sirene");
    Ok(r.tPorta>1.8f&&r.tIcone>1.8f&&r.tIcone<=r.tPorta&&r.tFala>r.tPorta+1&&r.texto==Pedido&&r.nome=="CHEFE"&&r.tFimFala-r.tInteira>1.5f&&!r.junto,$"  elevador abre em {r.tPorta:F1} s, ele fala de {r.tFala:F1} a {r.tFimFala:F1} s");
    Ok(erro<.6f,$"  icone dele no lugar certo do mapa (erro {erro:F2} px)");
    var ag=bb.GetComponent<UnityEngine.AI.NavMeshAgent>();var post=Campo<GuardPost[]>(bb,"posts").Single(p=>p.Vital==ve);for(int i=0;i<60*20&&(bb.transform.position-post.transform.position).magnitude>.15f;i++)Harness.Quadro();Ok((bb.transform.position-post.transform.position).magnitude<.15f&&g.LastVital==ve,$"  vai para o que sobrou: {Pontos[c]}");
    Quebra(ve);r=Olha_(60*9);Ok(r.min<.05f&&r.pisca<=2&&MathF.Abs(Nivel()-.3f)<.001f&&r.tSirene<0&&r.texto==Demitido&&r.nome=="CHEFE"&&r.tFimFala-r.tInteira>1f&&!r.junto,$"  3o ponto: quase tudo apaga (volta a 30%), sem sirene, e ele fala de {r.tFala:F1} a {r.tFimFala:F1} s");Derrota(Um<BossHealth>());for(int i=0;i<30;i++)Harness.Quadro();Ok(g.State==GameState.Won&&!boca.isPlaying&&!siren.isPlaying&&!fala.activeInHierarchy&&Originais(),"  fim: sem voz nem sirene, e os materiais do projeto continuam iguais");}return;}
  // apressado: o segundo cai logo depois do primeiro
  foreach(int espera in new[]{0,1,20,100,115,200,290,317,330,420,600}){Abre(100);Quebra(A("Gerador"));for(int i=0;i<espera;i++)Harness.Quadro();int antes=AudioSource.tocou.GetValueOrDefault("chefe_bronca");Quebra(A("Servidor"));var r=Olha_(60*12);
   bool certo=AudioSource.tocou.GetValueOrDefault("chefe_bronca")==antes&&AudioSource.tocou.GetValueOrDefault("chefe_pedido")==1&&r.tSirene<0&&r.texto==Pedido&&!fala.activeInHierarchy&&MathF.Abs(Nivel()-.62f)<.001f&&verm.All(l=>l.enabled)&&(antes==1)==(espera>=318);
   if(espera>=318&&r.tFala<1)certo=AudioSource.tocou["chefe_pedido"]==1&&!fala.activeInHierarchy&&MathF.Abs(Nivel()-.62f)<.001f;Ok(certo,$"segundo ponto {espera/60f:F2} s depois do primeiro: {(antes==1?"a ameaca ja tinha comecado":"so a fala do elevador")}");}
  // recomecar no meio do alarme volta tudo ao normal
  Abre(102);float amb=Amb();Quebra(A("Cofre"));for(int i=0;i<150;i++)Harness.Quadro();Abre(103);Ok(Nivel()==1&&MathF.Abs(Amb()-amb)<1e-4f&&!siren.isPlaying&&verm.All(l=>!l.enabled)&&Originais(),"recomecar no meio do alarme volta tudo ao normal");
  Ok(Todos<AudioSource>().Count==4&&Todos<AudioSource>().All(s=>!s.playOnAwake&&s.spatialBlend==0),"nenhum som toca sozinho ao abrir a cena");
  // as sirenes ficam encostadas na parede, abaixo do teto e sem nada na frente
  foreach(var d in Campo<Renderer[]>(al,"domes")){var p=d.transform.position;var f=d.transform.forward;bool livre=!Physics.Todos().OfType<BoxCollider>().Any(k=>!k.isTrigger&&Harness.DistCaixa(k,p+f*.3f)<.2f&&k.name!="Teto"),parede=Physics.Todos().OfType<BoxCollider>().Any(k=>k.gameObject.layer==0&&Harness.DistCaixa(k,p-f*.05f)<.001f);if(!livre||!parede)Ok(false,$"sirene em {p}: livre {livre}, na parede {parede}");}Ok(true,"nove sirenes presas na parede, com a frente livre");}
 static void FotosChefe(){Harness.Abre(80);Harness.Quadro();var bb=Um<BossBrain>();var b=bb.transform;var an=Campo<Animator>(bb,"animator");var pc=Um<PlayerController>();Breakable A(string n)=>Todos<Breakable>().FirstOrDefault(x=>x.name==n);
  void Foto(string n,Vector3 p,Vector3 alvo){var g=pc.transform.position;var o=new Vector3(p.x,1.65f,p.z);Olha(pc,p,(alvo-o).normalized);Harness.Quadro();Exporta(Aqui+""+n+".json");Harness.jogando=true;}
  Vector3 Rosto(float y=1.15f)=>b.position+new Vector3(0,y,0);
  Quebra(A("Grade"));Quebra(A("Gerador"));for(int i=0;i<60;i++)Harness.Quadro();Quebra(A("Cofre"));pc.transform.position=new Vector3(9f,0,-6.9f);for(int i=0;i<200&&b.position.x>14.0f;i++)Harness.Quadro();Foto("cf_1",new Vector3(10.4f,0,-6.5f),Rosto());
  pc.transform.position=new Vector3(2.5f,0,-9f);for(int i=0;i<900&&b.position.x>4f;i++)Harness.Quadro();Foto("cf_2",new Vector3(.9f,0,-6.9f),Rosto());
  pc.transform.position=new Vector3(-6f,0,-6.9f);for(int i=0;i<2000&&!(an.estado=="Socar"&&an.tempo>.33f);i++)Harness.Quadro();Foto("cf_3",new Vector3(-7.9f,0,-6.8f),new Vector3(-9.9f,1.25f,-5.1f));
  for(int i=0;i<900;i++)Harness.Quadro();pc.transform.position=new Vector3(-10.1f,0,-1.6f);for(int i=0;i<60;i++)Harness.Quadro();Foto("cf_4",new Vector3(-10.1f,0,-1.6f),new Vector3(-10.9f,1.15f,1.6f));
  Quebra(A("Servidor"));for(int i=0;i<90;i++)Harness.Quadro();Foto("cf_5",new Vector3(-10.1f,0,-1.6f),new Vector3(-11.1f,.5f,1.5f));}
 // o chefe chega: o jogador derruba o gerador, ve o elevador abrir e recua pelo corredor
 static PlayerAttack at_;static bool NavOk(Vector3 p)=>p.x>-14&&p.x<14.2f&&p.z>-14.5f&&p.z<4.5f;
 // portas abertas e moveis inteiros: 60 destinos sorteados em todas as salas
 static void Passeio(){Harness.Abre(72);Harness.Quadro();foreach(var x in Todos<Breakable>())if(x.name.StartsWith("Porta_")||x.name=="Grade")Quebra(x);var ld=Um<LockedDoor>();ld.Unlock();var pc=Um<PlayerController>();pc.transform.position=new Vector3(-4,0,-6.4f);for(int i=0;i<80;i++)Harness.Quadro();pc.transform.position=new Vector3(-13.9f,0,4.4f);
  var bb=Um<BossBrain>();bb.gameObject.comps.Remove(bb);Harness.vivos.Remove(bb);var b=bb.gameObject.transform;var ag=b.GetComponent<UnityEngine.AI.NavMeshAgent>();b.position=new Vector3(12.9f,0,-6.1f);ag.enabled=true;var R=new System.Random(8);float min=9,m=0;string em="";int ok=0,parcial=0;var salas=new HashSet<string>();
  string Sala(Vector3 p)=>p.z>-7.6f&&p.z<-4.6f?"corredor":p.z>=-4.6f?(p.x<-6?"servidor":p.x<6?"administrativo":"cofre"):p.x<-6?"gerador":p.x<-2?"almoxarifado":p.x<7?"recepcao":"copa";
  for(int k=0;k<60;k++){var d=new Vector3(-13.6f+27.2f*(float)R.NextDouble(),0,k%3==0?-6.8f+1.4f*(float)R.NextDouble():-14.2f+18.4f*(float)R.NextDouble());ag.SetDestination(d);var ant=b.position;int i=0;for(;i<60*40;i++){Harness.Quadro();m+=(b.position-ant).magnitude;ant=b.position;float f=Folga(b,out var qm);if(f<min){min=f;em=$"{qm} em {b.position}";}if(!ag.pathPending&&ag.remainingDistance<=ag.stoppingDistance&&ag.velocity.magnitude<.05f)break;}if(i<60*40){ok++;if(ag.parcial)parcial++;salas.Add(Sala(b.position));}}
  Ok(ok==60&&salas.Count==8,$"passeio: 60 destinos, {m:F0} m andados, {salas.Count} salas ({parcial} destinos caiam em cima de movel, e ele parou ao lado)");Ok(min>=.35f,$"passeio: menor folga {min:F2} m ({em})");}
 // ---------- mapa: tudo conferido por fora, a partir da imagem (25 px por metro, meio em X 0, Z -5, mostrada na metade)
 static Vector2 NaTela(Minimap mm,Vector3 p){var m=Campo<RectTransform>(mm,"map");var v=m.localRotation*Vector3.Scale(new Vector3(p.x*12.5f,(p.z+5f)*12.5f,0),m.localScale);return new Vector2(v.x+m.anchoredPosition.x,v.y+m.anchoredPosition.y);}
 static List<RectTransform> Marcas(Minimap mm)=>Campo<RectTransform>(mm,"map").kids.Cast<RectTransform>().Where(k=>k.gameObject.activeSelf).ToList();
 static void Mapa(){Harness.Abre(50);Harness.Quadro();var pc=Um<PlayerController>();var mm=Um<Minimap>();var seta=Campo<RectTransform>(mm,"arrow");var ic=Campo<UnityEngine.UI.RawImage[]>(mm,"vitalIcons");var vit=Campo<Breakable[]>(mm,"vitalPoints");var g=Um<GameManager>();
  bool Perto(Vector2 a,Vector2 b,float t=.05f)=>(a-b).magnitude<t;var moldura=(RectTransform)mm.transform;
  int caixas=Todos<Breakable>().Where(b=>b.GetComponentInParent<Trap>()==null).Sum(b=>b.GetComponents<BoxCollider>().Length);Ok(Marcas(mm).Count==caixas,$"uma marca para cada caixa que quebra: {Marcas(mm).Count}");
  var soltas=Todos<Breakable>().Where(b=>b.GetComponentInParent<Trap>()==null).SelectMany(b=>b.GetComponents<BoxCollider>()).ToList();Ok(soltas.All(b=>{var w=b.transform.TransformPoint(b.center);var alvo=new Vector2(w.x*12.5f,(w.z+5f)*12.5f);return Marcas(mm).Any(k=>Perto(k.anchoredPosition,alvo)&&MathF.Abs(k.sizeDelta.x-MathF.Max(b.size.x*12.5f,3))<.01f);}),"cada marca no lugar e no tamanho do objeto");
  // giro de verdade: uma marca comprida tem de apontar para o mesmo lado que o movel
  Ok(soltas.All(b=>{var w=b.transform.TransformPoint(b.center);var ponta=b.transform.TransformPoint(b.center+new Vector3(b.size.x/2,0,0));var k=Marcas(mm).OrderBy(q=>(q.anchoredPosition-new Vector2(w.x*12.5f,(w.z+5f)*12.5f)).magnitude+MathF.Abs(q.sizeDelta.x-MathF.Max(b.size.x*12.5f,3))).First();var v=k.localRotation*new Vector3(b.size.x*12.5f/2,0,0);return Perto(k.anchoredPosition+new Vector2(v.x,v.y),new Vector2(ponta.x*12.5f,(ponta.z+5f)*12.5f),.1f);}),"marcas giradas igual aos moveis");
  void Testa(string modo,bool gira,bool centro,float zoom){Poe(mm,"rotate",gira);Poe(mm,"keepPlayerCentered",centro);Poe(mm,"zoom",zoom);bool frente=true,direita=true,onde=true,emPe=true,noMeio=true;float longe=0;
   foreach(var pos in new[]{new Vector3(2.5f,0,-13.4f),new Vector3(-10,0,1),new Vector3(13,0,-6),new Vector3(-4,0,-9),new Vector3(0,0,-5)})foreach(var yaw in new[]{0f,37f,90f,135f,180f,-90f,-10f,300f}){pc.transform.position=pos;pc.transform.rotation=Quaternion.Euler(0,yaw,0);Harness.Quadro();
    var eu=seta.anchoredPosition;Vector2 F(Vector3 d)=>NaTela(mm,pc.transform.position+d*3)-eu;float r=gira?0:-yaw*MathF.PI/180;var cima=new Vector2(-MathF.Sin(r),MathF.Cos(r))*(37.5f*zoom);var lado=new Vector2(MathF.Cos(r),MathF.Sin(r))*(37.5f*zoom);
    onde&=Perto(eu,NaTela(mm,pc.transform.position));frente&=Perto(F(pc.transform.forward),cima,.1f);direita&=Perto(F(pc.transform.right),lado,.1f);var bico=seta.localRotation*Vector3.up;frente&=Perto(new Vector2(bico.x,bico.y)*(37.5f*zoom),cima,.1f);noMeio&=!centro||Perto(eu,Vector2.zero);
    for(int i=0;i<3;i++)emPe&=Perto(ic[i].rectTransform.anchoredPosition,NaTela(mm,vit[i].transform.position))&&MathF.Abs(ic[i].rectTransform.localRotation.z)<1e-6f&&seta.localScale.x==1;var cone=Campo<RectTransform>(mm,"cone");emPe&=Perto(cone.anchoredPosition,eu)&&cone.localRotation.z==seta.localRotation.z;
    foreach(var q in new[]{new Vector3(-14.25f,0,4.75f),new Vector3(14.25f,0,4.75f),new Vector3(-14.25f,0,-14.75f),new Vector3(14.25f,0,-14.75f),new Vector3(16.15f,0,-7.2f)})longe=MathF.Max(longe,NaTela(mm,q).magnitude);}
   Ok(frente&&direita&&onde&&emPe&&noMeio,$"{modo}: seta no lugar, frente certa, icones em pe");if(modo=="padrao")Ok(longe<moldura.sizeDelta.x/2-20,$"padrao: o andar inteiro cabe em qualquer giro ({longe:F0} de {moldura.sizeDelta.x/2:F0} px)");}
  Testa("padrao",true,false,1);Testa("jogador no meio",true,true,1);Testa("mapa parado",false,false,1);Testa("no meio com zoom 2",true,true,2);Testa("parado no meio, zoom 0,7",false,true,.7f);Poe(mm,"rotate",true);Poe(mm,"keepPlayerCentered",false);Poe(mm,"zoom",1f);
  // vira com o mouse e o mapa acompanha no mesmo quadro
  pc.transform.rotation=Quaternion.identity;Harness.Quadro();InputAction.valor["Olhar"]=new Vector2(450,0);Harness.Quadro();InputAction.valor.Clear();var mr=Campo<RectTransform>(mm,"map").localRotation;Ok(MathF.Abs(MathF.Atan2(mr.z,mr.w)*114.59156f-45)<.01f,"mouse vira 45 graus e o mapa gira 45 no mesmo quadro");
  // quebrar tira do mapa
  int antes=Marcas(mm).Count;var mesa=Todos<Breakable>().First(b=>b.name=="Mesa");Quebra(mesa);Harness.Quadro();Ok(antes-Marcas(mm).Count==3,"mesa quebrada some do mapa com o computador e o telefone");
  for(int i=0;i<3;i++){Ok(ic[i].texture.name==new[]{"Mapa_servidor","Mapa_gerador","Mapa_cofre"}[i]&&vit[i].name==new[]{"Servidor","Gerador","Cofre"}[i],"icone "+vit[i].name);Quebra(vit[i]);Harness.Quadro();Ok(ic.Count(x=>x.texture.name=="Mapa_destruido")==i+1&&ic[i].texture.name=="Mapa_destruido","vira X quando cai, e so ele");}
  foreach(var b in Todos<Breakable>())if(!b.IsBroken)Quebra(b);for(int i=0;i<3;i++)Harness.Quadro();Ok(Marcas(mm).Count==0&&g.Remaining==0,"tudo quebrado, mapa limpo");
  foreach(var (k,v) in AssetImporter.todos){var t=(TextureImporter)v;if(t.salvou!=1||t.textureCompression!=TextureImporterCompression.Uncompressed)Ok(false,"imagem importada errado: "+k);}Ok(AssetImporter.todos.Count==15,"quinze imagens sem compressao, importadas uma vez so");
  // chao livre com todas as portas no chao, para comparar com a imagem do mapa
  Harness.Abre(51);Harness.Quadro();foreach(var b in Todos<Breakable>())if(b.name.StartsWith("Porta_")||b.name=="Grade")Quebra(b);Harness.Quadro();var ld=Um<LockedDoor>();ld.Unlock();pc=Um<PlayerController>();ZeraMapa();pc.transform.position=new Vector3(-4,0,-6.4f);for(int i=0;i<80;i++)Harness.Quadro();
  var livre=Alcance(pc);File.WriteAllText(Aqui+"livre.json","["+string.Join(",",livre.Select(q=>$"[{N(q.Item1*P)},{N(q.Item2*P)}]"))+"]");Console.WriteLine($"  chao livre: {livre.Count} pontos");ZeraMapa();}
 static void Mouse(){Harness.Abre(4);var pc=Um<PlayerController>();var at=Um<PlayerAttack>();int g=0;at.Swung+=_=>g++;Harness.Quadro();
  Cursor.lockState=CursorLockMode.None;InputAction.valor["Bater"]=true;InputAction.novos.Add("Bater");Harness.Quadro();Ok(Cursor.lockState==CursorLockMode.Locked&&g==0,"clique depois do Esc so prende o mouse");
  for(int i=0;i<60*3;i++)Harness.Quadro();Ok(g is >=6 and <=7,$"segurar bate {g} vezes em 3 s");InputAction.valor["Bater"]=false;
  InputAction.valor["Olhar"]=new Vector2(0,5000);Harness.Quadro();Ok(MathF.Abs(Campo<float>(pc,"pitch")+85)<.01f,"nao vira de cabeca para baixo");InputAction.valor["Olhar"]=new Vector2(900,0);Harness.Quadro();InputAction.valor.Clear();var f=pc.transform.forward;Ok(f.x>.99f,"mouse para a direita vira 90 graus para a direita");
  float y=pc.transform.position.y;Ok(MathF.Abs(y)<.001f,"pe no chao");}
 static void Vitais(){foreach(var ord in new[]{new[]{0,1,2},new[]{0,2,1},new[]{1,0,2},new[]{1,2,0},new[]{2,0,1},new[]{2,1,0}}){
   // cena de teste: sala montada + os tres prefabs vitais + chefe
   Harness.jogando=false;Harness.Abre(10);Harness.jogando=false;foreach(var m in Harness.vivos.ToArray()){}Harness.vivos.Clear();
   Mundo.raizes.Clear();var raiz=new GameObject("Vitais");var gm=new GameObject("Jogo").AddComponent<GameManager>();var v=new Breakable[3];string[] nomes={"Servidor","Gerador","Cofre"};
   for(int i=0;i<3;i++){var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.db[Raiz+"/Prefabs/"+nomes[i]+".prefab"]);o.transform.SetParent(raiz.transform,false);o.transform.localPosition=new Vector3(i*4,0,0);v[i]=o.GetComponent<Breakable>();}
   Poe(gm,"breakablesRoot",raiz.transform);Poe(gm,"extrasRoot",new GameObject("Cenario").transform);Poe(gm,"vitalPoints",v);var ch=new GameObject("Chefe").AddComponent<BossHealth>();Poe(ch,"game",gm);Poe(gm,"boss",ch);
   Harness.jogando=true;Harness.Nasceu(gm.gameObject);Harness.Nasceu(raiz);Harness.Nasceu(ch.gameObject);Time.time=0;var D=new Vector3(0,0,1);
   bool Bate(int i,Tool t,int d)=>v[i].TakeHit(t,d,v[i].transform.position,D);bool tudo=true;void E(bool c,string m){if(!c){tudo=false;Ok(false,string.Join("",ord)+" "+m);}}
   E(!Bate(ord[0],Tool.Hands,1),"mao nao fere ponto vital");ch.Ready=true;ch.TakeHit(4);E(ch.Health==100,"chefe imune explorando");
   int extra=0;if(ord[0]==0){while(!v[0].IsBroken&&extra++<99)Bate(0,Tool.Extinguisher,2);E(extra==20,"servidor cai com 20 golpes de extintor");}else{E(!Bate(ord[0],Tool.Extinguisher,2),"extintor nao basta");for(int i=0;i<10;i++)Bate(ord[0],Tool.Sledgehammer,4);}
   E(gm.State==GameState.Exploring&&gm.VitalsDown==1,"1o ponto: livre");for(int i=0;i<10;i++)Bate(ord[1],Tool.Sledgehammer,4);E(gm.State==GameState.Defending&&gm.LastVital==v[ord[2]],"2o ponto: chefe defende");
   E(!Bate(ord[2],Tool.Sledgehammer,4),"ultimo blindado");int tombos=0,gol=0;while(gm.State==GameState.Defending&&tombos<20){ch.Ready=true;for(int i=0;i<3;i++)ch.TakeHit(4);tombos++;E(!ch.TakeHit(4),"caido nao apanha");E(ch.IsStunned&&ch.Health==100,"tombo sem perder vida");for(int i=0;i<4&&gm.State==GameState.Defending;i++){Time.time+=.8f;Bate(ord[2],Tool.Sledgehammer,4);gol++;}if(gm.State==GameState.Defending){Time.time+=1.5f;Harness.Quadro();E(!ch.IsStunned&&!Bate(ord[2],Tool.Sledgehammer,4),"levanta e blinda");}}
   E(gm.State==GameState.Fighting,"luta aberta");Time.time+=9;Harness.Quadro();ch.Ready=true;int n=0;while(gm.State==GameState.Fighting&&n<99){ch.TakeHit(4);n++;}E(gm.State==GameState.Won&&n==25,"vitoria com "+n);
   if(tudo)Ok(true,$"ordem {string.Join(" > ",ord.Select(i=>nomes[i]))}: {tombos} tombos, {gol} golpes no ultimo, {n} na luta, R$ {gm.Damage}");}}

 // ---------- tela: arvore de elementos (parte fixa) e o estado de cada um (parte que muda)
 static List<RectTransform> nosTela=new();static Dictionary<int,string> telaAntes=new();
 static string TelaFixa(){nosTela.Clear();telaAntes.Clear();var it=new List<string>();void No(RectTransform r,int pai){int eu=nosTela.Count;nosTela.Add(r);var im=r.GetComponent<UnityEngine.UI.Image>();var ri=r.GetComponent<UnityEngine.UI.RawImage>();var tx=r.GetComponent<UnityEngine.UI.Text>();var mk=r.GetComponent<UnityEngine.UI.RectMask2D>();
   bool cobre=r.anchorMin.x==0&&r.anchorMin.y==0&&r.anchorMax.x==1&&r.anchorMax.y==1;if(!cobre&&(r.anchorMin.x!=r.anchorMax.x||r.anchorMin.y!=r.anchorMax.y))throw new Exception("ancora esticada: "+r.name);var am=cobre?new Vector2(.5f,.5f):r.anchorMin;var tm=cobre?new Vector2(1920,1080):r.sizeDelta;
   it.Add($"{{\"n\":{S(r.name)},\"p\":{pai},\"a\":[{N(am.x)},{N(am.y)}],\"v\":[{N(r.pivot.x)},{N(r.pivot.y)}],\"t\":[{N(tm.x)},{N(tm.y)}],\"k\":\"{(im!=null?"img":ri!=null?"raw":tx!=null?"txt":"nada")}\",\"sp\":{S(im!=null&&im.sprite!=null?im.sprite.name:"")},\"ppu\":{N(im!=null?im.pixelsPerUnitMultiplier:1)},\"tam\":{(tx!=null?tx.fontSize:0)},\"al\":\"{(tx!=null?tx.alignment.ToString():"")}\",\"mask\":{(mk!=null?$"[{mk.softness.x},{mk.softness.y}]":"null")}}}");foreach(var k in r.kids)No((RectTransform)k,eu);}
  foreach(var k in Um<Canvas>().transform.kids)No((RectTransform)k,-1);return "{\"nos\":["+string.Join(",",it)+"],\"estado\":["+TelaMuda()+"]}";}
 static string TelaMuda(){var it=new List<string>();for(int i=0;i<nosTela.Count;i++){var r=nosTela[i];string e;if(r.morto||!r.gameObject.activeInHierarchy)e=$"[{i},0]";else{var g=r.GetComponent<UnityEngine.UI.Graphic>();var tx=g as UnityEngine.UI.Text;var ri=g as UnityEngine.UI.RawImage;
    e=$"[{i},1,{N(r.anchoredPosition.x)},{N(r.anchoredPosition.y)},{N(2*MathF.Atan2(r.localRotation.z,r.localRotation.w))},{N(r.localScale.x)},{(g!=null?C(g.color):"0")},{S(ri!=null?ri.texture.name:"")},{S(tx!=null?tx.text:"")},{N(r.anchorMin.x<r.anchorMax.x?1920:r.sizeDelta.x)}]";}
   if(telaAntes.GetValueOrDefault(i)!=e){telaAntes[i]=e;it.Add(e);}}return string.Join(",",it);}

 // ---------- cena para desenhar
 static string N(float f)=>f.ToString("0.#####",CultureInfo.InvariantCulture);static string V(Vector3 v)=>$"[{N(v.x)},{N(v.y)},{N(v.z)}]";static string Q(Quaternion q)=>$"[{N(q.x)},{N(q.y)},{N(q.z)},{N(q.w)}]";static string C(Color c)=>$"[{N(c.r)},{N(c.g)},{N(c.b)},{N(c.a)}]";static string S(string s)=>System.Text.Json.JsonSerializer.Serialize(s);
 static string Rb(Component f){var r=f.GetComponent<Rigidbody>();return r==null?"null":$"{{\"m\":{N(r.mass)},\"v\":{V(r.linearVelocity)},\"w\":{V(r.angularVelocity)},\"kin\":{(r.isKinematic?"true":"false")},\"ld\":{N(r.linearDamping)},\"ad\":{N(r.angularDamping)}}}";}
 static string Col(Component f){var b=f.GetComponent<BoxCollider>();if(b!=null&&!b.isTrigger)return $"{{\"c\":{V(b.center)},\"s\":{V(b.size)}}}";return f.GetComponent<MeshCollider>()!=null?"\"casco\"":"null";}
 static void Quebra(Breakable b){b.Locked=false;var c=b.GetComponent<BoxCollider>();var alvo=c.transform.TransformPoint(c.center);var olho=new Vector3(alvo.x,1.65f,alvo.z-1.4f);var d=(alvo-olho).normalized;for(int i=0;i<99&&!b.IsBroken;i++)b.TakeHit(Tool.Sledgehammer,4,alvo-d*.3f,d);}
 static void Fisicas(){Harness.Abre(21);Harness.Quadro();foreach(var b in Todos<Breakable>())if(!b.IsBroken)Quebra(b);Harness.Quadro();Exporta(Aqui+"tudo.json");Harness.jogando=true;}
 // o que aparece: malhas ligadas, e as maos do jogador, que trocam
 static List<MeshFilter> Malhas()=>Todos<MeshFilter>().Where(m=>m.gameObject.layer==GameLayers.Player||m.gameObject.activeInHierarchy).ToList();
 // tamanho e materiais, para o que muda de tamanho (fumaca, clarao) ou de cor (luminaria apagada)
 static float Tam(Transform t){float k=1;for(;t is not null;t=t.parent)k*=t.localScale.x;return k;}
 static string Veste(MeshFilter f)=>$"[{string.Join(",",f.GetComponent<MeshRenderer>().mats.Select(m=>S(m.name)))}]";
 static bool NaMao(Transform t){for(;t is not null;t=t.parent)if(t.GetComponent<ThrownItem>()!=null)return true;return false;}
 static void Exporta(string arq){Harness.jogando=false;var sb=new StringBuilder("{\"malhas\":[");var it=new List<string>();var mats=new Dictionary<string,Material>();
  foreach(var f in Malhas()){var r=f.GetComponent<MeshRenderer>();var t=f.transform;string dono="";for(var p=t;p is not null;p=p.parent)if(p.parent is null)dono=p.name;foreach(var m in r.mats)mats[m.name]=m;
   it.Add($"{{\"fbx\":{S(f.sharedMesh.arquivo)},\"no\":{S(f.sharedMesh.name)},\"nome\":{S(f.name)},\"raiz\":{S(dono)},\"p\":{V(t.position)},\"q\":{Q(t.rotation)},\"e\":{N(Tam(t))},\"mats\":[{string.Join(",",r.mats.Select(m=>S(m.name)))}],\"sombra\":{(r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.On?"true":"false")},\"camada\":{f.gameObject.layer},\"ativo\":{(f.gameObject.activeInHierarchy?"true":"false")},\"rb\":{Rb(f)},\"col\":{Col(f)}}}");}
  foreach(var (k,o) in AssetDatabase.db)if(k.StartsWith(Raiz+"/Materiais/")&&!mats.ContainsKey(o.name))mats[o.name]=(Material)o;foreach(var m in Vivos())mats[m.name]=m;
  sb.Append(string.Join(",",it)).Append("],\"materiais\":{").Append(string.Join(",",mats.Select(m=>$"{S(m.Key)}:{{\"cor\":{C((Color)m.Value.p["_BaseColor"])},\"liso\":{N((float)m.Value.p["_Smoothness"])},\"brilho\":{(m.Value.p.TryGetValue("_EmissionColor",out var e)?C((Color)e):"null")}}}")));
  sb.Append("},\"luzes\":[").Append(string.Join(",",Todos<Light>().Select(l=>$"{{\"tipo\":\"{l.type}\",\"cor\":{C(l.color)},\"i\":{N(l.enabled&&l.gameObject.activeInHierarchy?l.intensity:0)},\"alcance\":{N(l.range)},\"p\":{V(l.transform.position)},\"d\":{V(l.transform.forward)}}}")));
  var cam=Camera.main;sb.Append($"],\"camera\":{{\"p\":{V(cam.transform.position)},\"q\":{Q(cam.transform.rotation)},\"fov\":{N(cam.fieldOfView)},\"perto\":{N(cam.nearClipPlane)},\"fundo\":{C(cam.backgroundColor)}}},\"ambiente\":[{C(RenderSettings.ambientSkyColor)},{C(RenderSettings.ambientEquatorColor)},{C(RenderSettings.ambientGroundColor)}],\"tela\":{TelaFixa()},\"nada\":[");
  sb.Append("],\"caixas\":[").Append(string.Join(",",Physics.Todos().OfType<BoxCollider>().Where(b=>!b.isTrigger).Select(b=>$"{{\"nome\":{S(b.name)},\"c\":{V(b.transform.TransformPoint(b.center))},\"q\":{Q(b.transform.rotation)},\"s\":{V(b.size)},\"camada\":{b.gameObject.layer}}}")));
  sb.Append("],\"chefe\":").Append(ChefeJson()).Append("}");File.WriteAllText(arq,sb.ToString());Console.WriteLine($"cena exportada: {Todos<MeshFilter>().Count} malhas, {mats.Count} materiais");}

 // luz de agora: intensidades, ambiente e brilho dos materiais que o alarme muda
 static Material[] Vivos(){var al=Todos<OfficeAlarm>().FirstOrDefault();return al==null||!Harness.vivos.Contains(al)?new Material[0]:new[]{Campo<Material>(al,"lampGlow"),Campo<Material>(al,"beaconGlow")};}
 static string LuzJson()=>$"{{\"tiro\":{(Todos<Light>().FindIndex(l=>l.name=="Luz do tiro"&&l.gameObject.activeInHierarchy) is >=0 and var k?$"[{k},{V(Todos<Light>()[k].transform.position)}]":"null")},\"i\":[{string.Join(",",Todos<Light>().Where(l=>l.name!="Luz da explosao").Select(l=>N(l.enabled&&l.gameObject.activeInHierarchy?l.intensity:0)))}],\"novas\":[{string.Join(",",Todos<Light>().Where(l=>l.name=="Luz da explosao"&&l.gameObject.activeInHierarchy).Select(l=>$"{{\"tipo\":\"Point\",\"cor\":{C(l.color)},\"i\":{N(l.intensity)},\"alcance\":{N(l.range)},\"p\":{V(l.transform.position)}}}"))}],\"amb\":[{C(RenderSettings.ambientSkyColor)},{C(RenderSettings.ambientEquatorColor)},{C(RenderSettings.ambientGroundColor)}],\"brilho\":{{{string.Join(",",Vivos().Select(m=>$"{S(m.name)}:{C(m.GetColor("_EmissionColor"))}"))}}}}}";
 static string ChefeJson(){var b=Todos<BossBrain>().FirstOrDefault();if(b==null)return "null";var a=Campo<Animator>(b,"animator");var h=a.historia;return $"{{\"p\":{V(a.transform.position)},\"q\":{Q(a.transform.rotation)},\"clipe\":{S(a.estado??"Parado")},\"t\":{N(a.tempo)},\"n\":{h.Count},\"desde\":{N(h.Count>0?Time.time-h[^1].Item1:9)}}}";}
 // ---------- filme: o jogo de verdade rodando com um jogador ensaiado
 static Dictionary<GameObject,int> ids=new();static int Id(GameObject g){if(!ids.TryGetValue(g,out int i))ids[g]=i=ids.Count;return i;}
 static void Filme(string arq,bool mapa=false,bool comChefe=false,bool chegada=false,bool defesa=false,bool luta=false,bool armas=false,bool raiva=false,bool provas=false,bool pistola=false,bool cenario=false){ZeraMapa();CharacterController.corpo=raiva;
  Harness.Abre(5);ids.Clear();Harness.Quadro();if(mapa){Um<PlayerAttack>().PickUp(Tool.Sledgehammer);Um<GameHud>().Say("Destrua os três pontos vitais: servidor, gerador e cofre",6f);Harness.Quadro();}AudioSource.lista.Clear();var pc=Um<PlayerController>();var at=Um<PlayerAttack>();var hud=Um<GameHud>();var cam=Camera.main.transform;
  Exporta(Aqui+"filme_cena.json");Harness.jogando=true;var malhas=Malhas();foreach(var m in malhas)Id(m.gameObject);
  var pos=new Dictionary<GameObject,(Vector3,Quaternion)>();var tam=new Dictionary<GameObject,float>();var roupa=new Dictionary<GameObject,string>();foreach(var m in malhas){pos[m.gameObject]=(m.transform.position,m.transform.rotation);tam[m.gameObject]=Tam(m.transform);roupa[m.gameObject]=Veste(m);}var fis=Todos<Rigidbody>().ToDictionary(r=>r.gameObject,r=>!r.isKinematic);
  var sb=new StringBuilder("{\"quadros\":[");int nq=0,vis=0;bool par=false,oculto=false;var naMao=new HashSet<GameObject>();var tempos=new List<(float t,int v)>();
  string luz="";var fontes=new Dictionary<(AudioSource,float),(int v,float off,List<string> vols)>();
  void Grava(){par=!par;if(!par)return;string l=LuzJson(),nl=l==luz?"null":l;luz=l;if(!oculto)foreach(var s in Todos<AudioSource>())if(s.isPlaying){var k=(s,s.desde);if(!fontes.ContainsKey(k))fontes[k]=(vis,Time.time-s.desde,new());fontes[k].vols.Add(N(s.volume));}var agora=Malhas();var conj=agora.Select(m=>m.gameObject).ToHashSet();
   string some=string.Join(",",pos.Keys.Where(g=>!conj.Contains(g)).Select(g=>Id(g)));foreach(var g in pos.Keys.Where(g=>!conj.Contains(g)).ToArray()){pos.Remove(g);fis.Remove(g);}
   var nasce=new List<string>();var mexe=new List<string>();var segura=new List<string>();var solta=new List<string>();var gela=new List<string>();var maos=new List<string>();var veste=new List<string>();
   foreach(var m in agora){var g=m.gameObject;var p=(m.transform.position,m.transform.rotation);var r=g.GetComponent<Rigidbody>();bool jog=g.layer==GameLayers.Player&&g.transform.GetComponentInParent<PlayerController>()!=null;
    if(jog){if(g.activeInHierarchy)maos.Add($"[{Id(g)},{V(p.Item1)},{Q(p.Item2)},{N(Tam(m.transform))}]");continue;}float e=Tam(m.transform);string v0=Veste(m);
    if(!pos.ContainsKey(g)){nasce.Add($"{{\"id\":{Id(g)},\"fbx\":{S(m.sharedMesh.arquivo)},\"no\":{S(m.sharedMesh.name)},\"nome\":{S(g.name)},\"raiz\":\"\",\"p\":{V(p.Item1)},\"q\":{Q(p.Item2)},\"e\":{N(e)},\"mats\":{v0},\"sombra\":{(m.sharedMesh.arquivo is "Fumaca" or "Clarao"?"false":"true")},\"rb\":{Rb(m)},\"col\":{Col(m)}}}");pos[g]=p;tam[g]=e;roupa[g]=v0;fis[g]=r!=null;continue;}if(roupa[g]!=v0){veste.Add($"[{Id(g)},{v0}]");roupa[g]=v0;}
    var a=pos[g];if((a.Item1-p.Item1).magnitude>1e-5f||Quaternion.Angle(a.Item2,p.Item2)>.05f||MathF.Abs(tam[g]-e)>1e-4f){mexe.Add($"[{Id(g)},{V(p.Item1)},{Q(p.Item2)},{N(e)}]");pos[g]=p;tam[g]=e;}if(NaMao(m.transform)&&naMao.Add(g))segura.Add(Id(g).ToString());
    bool din=r!=null&&!r.isKinematic;bool era=fis.GetValueOrDefault(g);if(din&&!era)solta.Add($"{{\"id\":{Id(g)},\"rb\":{Rb(m)}}}");if(era&&!din)gela.Add(Id(g).ToString());fis[g]=din;}
   if(!oculto){tempos.Add((Time.time,vis));vis++;}
   sb.Append(nq++>0?",":"").Append($"{{\"oculto\":{(oculto?1:0)},\"fov\":{N(Camera.main.fieldOfView)},\"cam\":[{V(cam.position)},{Q(cam.rotation)}],\"maos\":[{string.Join(",",maos)}],\"some\":[{some}],\"nasce\":[{string.Join(",",nasce)}],\"mexe\":[{string.Join(",",mexe)}],\"veste\":[{string.Join(",",veste)}],\"segura\":[{string.Join(",",segura)}],\"solta\":[{string.Join(",",solta)}],\"gela\":[{string.Join(",",gela)}],\"tela\":[{(oculto?"":TelaMuda())}],\"luz\":{nl},\"chefe\":{ChefeJson()}}}");}
  float vy=0,vp=0,passo=luta?1:.75f;void Quadro(Vector3? olhar,Vector3? ir,bool bate){
   if(olhar is Vector3 o){var d=(o-cam.position).normalized;float yaw=MathF.Atan2(d.x,d.z)*57.29578f,pit=-MathF.Asin(d.y)*57.29578f;float cy=MathF.Atan2(pc.transform.forward.x,pc.transform.forward.z)*57.29578f,cp=Campo<float>(pc,"pitch");float ey=yaw-cy;while(ey>180)ey-=360;while(ey<-180)ey+=360;float ep=pit-cp;
    vy+=(Mathf.Clamp(ey*7f,-190f,190f)-vy)*.16f;vp+=(Mathf.Clamp(ep*7f,-120f,120f)-vp)*.16f;InputAction.valor["Olhar"]=new Vector2(vy/60f*10f,-vp/60f*10f)*(pc.Aiming?1/.55f:1);}else InputAction.valor["Olhar"]=Vector2.zero;
   if(ir is Vector3 w){var d=w-pc.transform.position;d.y=0;float k=Mathf.Clamp(d.magnitude/.5f,0f,1f)*passo;d=d.normalized;InputAction.valor["Andar"]=new Vector2(Vector3.Dot(d,pc.transform.right)*k,Vector3.Dot(d,pc.transform.forward)*k);}else InputAction.valor["Andar"]=Vector2.zero;
   InputAction.valor["Bater"]=bate;if(bate)Guarda();var era=pc.transform.position;Harness.Quadro();
   if(luta){bool L(float x,float z)=>UnityEngine.AI.NavMesh.Livre(UnityEngine.AI.NavMesh.Cel(new Vector3(x,0,z)));UnityEngine.AI.NavMesh.Refaz();var q=pc.transform.position;if(!L(q.x,q.z)&&L(era.x,era.z))pc.transform.position=L(q.x,era.z)?new Vector3(q.x,q.y,era.z):L(era.x,q.z)?new Vector3(era.x,q.y,q.z):era;}   // o corpo de mentira nao bate em parede
   Grava();}
  void Vai(Vector3 ir,Vector3 olhar,int max=400,float perto=.08f){int n=0;while(n++<max){var d=ir-pc.transform.position;d.y=0;if(d.magnitude<perto)break;Quadro(olhar,ir,false);}}
  void Para(Vector3 olhar,int n){for(int i=0;i<n;i++)Quadro(olhar,null,false);}
  void Corta(Vector3 p,Vector3 olhar){vy=vp=0;var o=new Vector3(p.x,1.65f,p.z);Olha(pc,p,(olhar-o).normalized);}
  // mostra os primeiros e os ultimos golpes; o meio passa sem gravar
  void Ataca(Breakable b,Vector3 pf,int mostra=99){var c=Cel(pf);if(Mira(pc,b,new HashSet<(int,int)>{c},out var p,out var d,true)==0)throw new Exception("filme: sem mira em "+b.name);var alvo=new Vector3(p.x,1.65f,p.z)+d*1.6f;Vai(p,alvo,260,.1f);for(int i=0;i<10;i++)Quadro(alvo,p,false);
   int g=0;void C(Tool _)=>g++;at.Swung+=C;int n=0;while(!b.morto&&n++<3000){int falta=(Campo<int>(b,"toughness")+new[]{1,2,4}[(int)at.Current]-1)/new[]{1,2,4}[(int)at.Current];oculto=g>mostra&&falta>mostra;Quadro(alvo,p,true);}oculto=false;at.Swung-=C;for(int i=0;i<10;i++)Quadro(alvo,p,false);}
  Breakable B(string n,float x,float z)=>Todos<Breakable>().Where(b=>b.name==n).OrderBy(b=>(b.transform.position-new Vector3(x,0,z)).magnitude).First();
  if(provas){int n;var ca=Pasta();
   // 1. o quadro do corredor esconde uma prova
   oculto=true;for(int i=0;i<500;i++)Quadro(new Vector3(0,1.5f,-7.6f),null,false);var e=ca[3];var q=Todos<Breakable>().Where(b=>b.name=="Quadro"&&b.transform.position.z is <-4.4f and >-8).OrderBy(b=>MathF.Abs(b.transform.position.x-2.5f)).First();Poe(e,"hidingPlace",q);
   Mira(pc,q,Alcance(pc),out var pf,out var df,true);var olha=pf+Vector3.up*1.65f+df*1.6f;Corta(pf-new Vector3(df.x,0,df.z)*.9f,olha);for(int i=0;i<4;i++)Quadro(olha,null,false);oculto=false;for(int i=0;i<14;i++)Quadro(olha,null,false);Ataca(q,pf);
   for(int i=0;i<34;i++)Quadro(e.transform.position,null,false);n=0;while(!e.Collected&&n++<60)Quadro(e.transform.position+Vector3.up*.1f,e.transform.position,false);for(int i=0;i<170;i++)Quadro(new Vector3(6,1.5f,-6.1f),null,false);
   // 2. a pasta no Tab
   oculto=true;Acha(pc,0);Acha(pc,1);Corta(new Vector3(-9,0,-6.1f),new Vector3(8,1.4f,-6.1f));for(int i=0;i<700;i++)Quadro(new Vector3(8,1.4f,-6.1f),null,false);oculto=false;for(int i=0;i<8;i++)Quadro(new Vector3(8,1.4f,-6.1f),null,false);InputAction.valor["Pasta"]=true;for(int i=0;i<200;i++)Quadro(new Vector3(8,1.4f,-6.1f),null,false);InputAction.valor["Pasta"]=false;for(int i=0;i<8;i++)Quadro(new Vector3(8,1.4f,-6.1f),null,false);
   // 3. as seis na mao e o chefe cai
   oculto=true;at.PickUp(Tool.Sledgehammer);foreach(var x in Portas3)if(Todos<Breakable>().Any(b=>b.name==x))Quebra(Acha(x));foreach(var x in new[]{"Servidor","Gerador"})Quebra(Acha(x));for(int i=2;i<5;i++)if(!ca[i].Collected)Acha(pc,i);var bb=Um<BossBrain>();var bh=Um<BossHealth>();pc.transform.position=new Vector3(4.6f,0,-9.4f);n=0;while((!bb.OnGuard||Um<GameHud>().BossIsSpeaking)&&n++<3600)Quadro(new Vector3(4.6f,1.4f,-7),null,false);for(int i=0;i<3;i++)bh.TakeHit(4);for(int i=0;i<30;i++)Quadro(new Vector3(4.6f,1.4f,-7),null,false);Quebra(Acha("Cofre"));Quadro(new Vector3(4.6f,1.4f,-7),null,false);Acha(pc,5);
   n=0;while((!bh.Ready||Um<GameHud>().BossIsSpeaking)&&n++<900){Um<PlayerHealth>().enabled=true;pc.transform.position=new Vector3(0,0,-6.1f);Quadro(new Vector3(8,1.4f,-6.1f),null,false);}while(bh.Health>4)bh.TakeHit(4);var pe=bb.transform.position;var lado=new Vector3(10,0,-3.6f)-pe;lado.y=0;Corta(pe+lado.normalized*1.9f,pe+Vector3.up*1.2f);for(int i=0;i<2;i++)Quadro(bb.transform.position+Vector3.up*1.2f,null,false);oculto=false;n=0;while(Um<GameManager>().State==GameState.Fighting&&n++<90)Quadro(bb.transform.position+Vector3.up*1.2f,null,true);
   if(Um<GameManager>().State!=GameState.Won||!ca.IsComplete)throw new Exception("filme: nao acabou");for(int i=0;i<330;i++)Quadro(bb.transform.position+Vector3.up*.6f,null,false);
  }else if(raiva){var bb=Um<BossBrain>();var bh=Um<BossHealth>();var rv=Raiva();int n;
   void Corre(Vector3 olhar,int antes,int depois,Func<Vector3> depoisOlha=null,Vector3? durante=null){for(int i=0;i<antes;i++)Quadro(olhar,null,false);if(!rv.Ready)throw new Exception("filme: raiva em "+rv.Level);InputAction.novos.Add("Investida");n=0;do Quadro(durante is Vector3 du&&pc.transform.position.z>-5.2f?du:olhar,null,false);while(rv.Charging&&n++<100);for(int i=0;i<depois;i++)Quadro(depoisOlha==null?null:depoisOlha(),null,false);}
   // 1. falta um objeto: quebra, enche, e atravessa a porta do administrativo e as mesas
   oculto=true;for(int i=0;i<430;i++)Quadro(new Vector3(0,1.5f,-7.6f),null,false);foreach(var x in Todos<Breakable>().Where(x=>x.transform.position.z<-8&&x.IsLight).Take(12).ToList())if(!x.IsBroken&&rv.Level<.9f){Quebra(x);Quadro(new Vector3(0,1.5f,-7.6f),null,false);}Poe(rv,"amount",93f);
   var pm=Acha("Porta_madeira").transform.position;var alvo=Todos<Breakable>().Where(x=>!x.IsBroken&&x.name is "Quadro" or "Planta" or "Lixeira"&&x.transform.position.z is <-4.4f and >-8).OrderBy(x=>Plano(x.transform.position-new Vector3(pm.x,0,-6.5f))).First();Console.WriteLine($"    {alvo.name} {alvo.transform.position}, porta {pm}");
   Mira(pc,alvo,Alcance(pc),out var pf,out var df,true);Corta(pf-new Vector3(df.x,0,df.z)*.5f,pf+Vector3.up*1.65f+df*1.6f);for(int i=0;i<4;i++)Quadro(pf+Vector3.up*1.65f+df*1.6f,null,false);oculto=false;Ataca(alvo,pf);
   var olhaP=new Vector3(pm.x-.3f,1.5f,-2.8f);Vai(new Vector3(pm.x+.55f,0,-7f),new Vector3(pm.x,1.45f,-4.6f),160);Corre(olhaP,45,55,()=>new Vector3(pm.x-1.5f,.6f,-1f),new Vector3(pm.x-2.6f,1.3f,-.9f));
   // 2. a porta de aco, sem marreta
   oculto=true;Enche();var pa=Acha("Porta_aco").transform.position;Corta(new Vector3(pa.x,0,-7),new Vector3(pa.x,1.4f,0));for(int i=0;i<5;i++)Quadro(new Vector3(pa.x,1.4f,0),null,false);oculto=false;Corre(new Vector3(pa.x-.9f,1.4f,0),30,50);
   // 3. o chefe de guarda
   oculto=true;foreach(var x in new[]{"Servidor","Gerador"})Quebra(Acha(x));foreach(var x in Portas3)if(Todos<Breakable>().Any(b=>b.name==x))Quebra(Acha(x));at.PickUp(Tool.Sledgehammer);Corta(new Vector3(4.6f,0,-9.4f),new Vector3(4.6f,1.4f,-7));n=0;while((!bb.OnGuard||Campo<GameObject>(hud,"speech").activeSelf)&&n++<3600)Quadro(new Vector3(4.6f,1.4f,-7),null,false);Enche();Vector3 R4(float y=1.3f)=>bb.transform.position+Vector3.up*y;Corta(new Vector3(10.1f,0,-5.6f),R4());for(int i=0;i<4;i++)Quadro(R4(),null,false);oculto=false;Corre(R4(),34,20,()=>R4(.5f));if(!bh.IsStunned)throw new Exception("filme: ele nao caiu");var cf=B("Cofre",10,2.4f);Mira(pc,cf,Alcance(pc),out var pk,out var dk,true);Vai(pk,pk+Vector3.up*1.65f+dk*1.6f,70,.1f);for(int i=0;i<75;i++)Quadro(pk+Vector3.up*1.65f+dk*1.6f,null,true);
  }else if(cenario){var arma=Arma();var bb=Um<BossBrain>();var bh=Um<BossHealth>();int n;
   bool Reto(Vector3 alvo,float g)=>Vector3.Angle(cam.forward,alvo-cam.position)<g;
   void Tiro(Func<Vector3> alvo,int mira,int depois,float g=.6f){for(int i=0;i<mira;i++)Quadro(alvo(),null,false);n=0;while(!Reto(alvo(),g)&&n++<60)Quadro(alvo(),null,false);InputAction.novos.Add("Bater");for(int i=0;i<depois;i++)Quadro(alvo(),null,false);}
   CeilingLamp Lu(float x,float z)=>Lustres().First(l=>Plano(l.transform.position-new Vector3(x,0,z))<.1f);
   // 1. corredor: mira de longe no extintor
   oculto=true;arma.Take();arma.AddBullets(21);var longe=new Vector3(-13,1.2f,-6.1f);Corta(new Vector3(-1.4f,0,-6.7f),longe);for(int i=0;i<430;i++)Quadro(longe,null,false);var ta=Todos<PressureTank>().First(x=>x.transform.position.x==-7.4f);Vector3 Ext()=>new Vector3(-7.4f,1.12f,-4.85f);oculto=false;Para(longe,14);for(int i=0;i<26;i++)Quadro(Ext(),null,false);MiraLiga(true);Tiro(Ext,60,24);MiraLiga(false);for(int i=0;i<190;i++)Quadro(new Vector3(-8,1.3f,-6),null,false);if(!ta.morto)throw new Exception("filme: extintor inteiro");
   // 2. do outro lado do corredor: as luminarias caem e escurece
   oculto=true;Coisa(Lu(3,-6.1f)).TakeHit(Tool.Extinguisher,5,default,Vector3.down);Corta(new Vector3(4.4f,0,-6.1f),new Vector3(13,1.2f,-6.1f));for(int i=0;i<30;i++)Quadro(new Vector3(13,1.2f,-6.1f),null,false);oculto=false;Para(new Vector3(13,1.5f,-6.1f),10);foreach(var x in new[]{8f,12.4f}){var l=Lu(x,-6.1f);var o=l.transform.position-Vector3.up*.08f;Tiro(()=>o,x==8?30:24,20,.3f);}for(int i=0;i<150;i++)Quadro(new Vector3(13,1.3f,-6.1f),null,false);
   // 3. o chefe de guarda no cofre: quebra no ar o que ele joga, acerta a cabeca, e a luminaria cai nele
   oculto=true;foreach(var x in Portas3)if(Todos<Breakable>().Any(b=>b.name==x))Quebra(Acha(x));foreach(var x in new[]{"Servidor","Gerador"})Quebra(Acha(x));Aperta("Recarregar");Corta(new Vector3(4.6f,0,-9.4f),new Vector3(4.6f,1.4f,-7));n=0;while((!bb.OnGuard||Campo<GameObject>(hud,"speech").activeSelf||!bh.Ready)&&n++<3600)Quadro(new Vector3(4.6f,1.4f,-7),null,false);
   Vector3 Ca()=>Cabeca(bh);var pe=new Vector3(10.6f,0,-3.9f);Corta(pe,Ca());MiraLiga(true);while(Todos<ThrownItem>().Any()||an2()=="Arremessar")Quadro(Ca(),null,false);string an2()=>Campo<Animator>(bb,"animator").estado;for(int i=0;i<30;i++)Quadro(Ca(),null,false);oculto=false;n=0;ThrownItem Voa()=>Todos<ThrownItem>().FirstOrDefault(x=>Campo<bool>(x,"flying"));while(Voa()==null&&n++<300)Quadro(Ca(),null,false);var it=Voa();n=0;Vector3 It()=>it.morto?Ca():Campo<Vector3>(it,"middle");while(!it.morto&&n++<40){if(n>7&&Reto(It(),2.5f))InputAction.novos.Add("Bater");Quadro(It(),null,false);}Console.WriteLine($"    no ar: {it.morto}, vida {Um<PlayerHealth>().Health}, {Palavra()}");
   Tiro(Ca,40,70,.5f);Console.WriteLine($"    cabeca: {bh.HitsTaken} {Palavra()}");var lu=Lu(8.4f,1.4f);Vector3 Lp()=>lu.morto||Campo<bool>(lu,"falling")?Ca():lu.transform.position-Vector3.up*.08f;MiraLiga(false);Tiro(Lp,30,1,.25f);for(int i=0;i<150;i++)Quadro(bb.transform.position+Vector3.up*(bh.IsStunned?.6f:1.5f),null,false);Console.WriteLine($"    chefe caido: {bh.IsStunned}, luminaria {lu.morto}, balas {arma.Loaded}");
  }else if(pistola){var arma=Arma();var bb=Um<BossBrain>();var bh=Um<BossHealth>();int n;
   void Tiro(Vector3 alvo,int mira,int depois){for(int i=0;i<mira;i++)Quadro(alvo,null,false);InputAction.novos.Add("Bater");for(int i=0;i<depois;i++)Quadro(alvo,null,false);}
   Vector3 Meio(Breakable x)=>x.GetComponent<BoxCollider>().bounds.center;
   // 1. sala do cofre: tira a pistola da parede e olha para ela na mao
   oculto=true;Quebra(Acha("Porta_aco"));arma.AddBullets(21);for(int i=0;i<230;i++)Quadro(new Vector3(-10,1.3f,-4.6f),null,false);var pla=new Vector3(6.35f,1.55f,-2);Corta(new Vector3(9.4f,0,-2.5f),pla);for(int i=0;i<4;i++)Quadro(pla,null,false);oculto=false;Para(pla,26);n=0;while(!arma.Owned&&n++<200)Quadro(pla,new Vector3(6.9f,0,-2),false);
   for(int i=0;i<46;i++)Quadro(new Vector3(6.3f,1.9f,1),new Vector3(8f,0,-2.6f),false);var qd=B("Quadro",6.3f,1);Vai(new Vector3(8.6f,0,-2.4f),Meio(qd),60);Tiro(Meio(qd),14,34);var q2=B("Quadro",14,1);Tiro(Meio(q2),56,34);
   // 2. do corredor: esvazia o pente nos servidores, o ferrolho trava e ele recarrega
   oculto=true;var sv=B("Servidor",-10,2);Corta(new Vector3(-9.2f,0,-6.9f),Meio(sv));for(int i=0;i<30;i++)Quadro(Meio(sv),null,false);oculto=false;for(int k=0;k<5;k++)Tiro(Meio(sv)+new Vector3(k%2*.24f-.12f,.16f*(k%3),0),k==0?12:3,29);for(int i=0;i<128;i++)Quadro(Meio(sv),null,false);
   {var c=Todos<GunScrap>().Where(x=>x.gameObject.activeInHierarchy).OrderBy(x=>Plano(x.transform.position-pc.transform.position)).Skip(2).First().transform.position;for(int i=0;i<70;i++)Quadro(c,null,false);}
   // 3. o chefe: tres tiros e ele cai
   oculto=true;Quebra(B("Gerador",-10,-11.6f));if(!sv.morto)Quebra(sv);n=0;while((!bb.OnGuard||Campo<GameObject>(hud,"speech").activeSelf)&&n++<3600)Quadro(new Vector3(-10,1.3f,-4.6f),null,false);Vector3 R(float y=1.3f)=>bb.transform.position+Vector3.up*y;Corta(new Vector3(10,0,-3.4f),R());for(int i=0;i<4;i++)Quadro(R(),null,false);oculto=false;for(int k=0;k<3;k++)Tiro(R(),k==0?22:4,30);for(int i=0;i<80;i++)Quadro(R(bh.IsStunned?.4f:1.2f),null,false);Console.WriteLine($"    chefe caido: {bh.IsStunned}, balas {arma.Loaded} / {arma.Spare}");
  }else if(armas){var gr=Um<PlayerGrab>();var arma=Arma();var bb=Um<BossBrain>();var bh=Um<BossHealth>();int n;
   void Clica(string bt,Vector3? olhar,Vector3? ir=null){InputAction.novos.Add(bt);Quadro(olhar,ir,false);}
   // anda ate o objeto, pega, mira no alvo e arremessa
   void Pega2(Breakable x,Vector3 pf){if(Mira(pc,x,new HashSet<(int,int)>{Cel(pf)},out var p,out var d,true)==0)throw new Exception("filme: sem mira em "+x.name);var o=new Vector3(p.x,1.65f,p.z)+d*1.7f;Vai(p,o,260,.1f);for(int i=0;i<14;i++)Quadro(o,p,false);Clica("Pegar",o,p);for(int i=0;i<16;i++)Quadro(o,p,false);if(!gr.Holding)throw new Exception("filme: nao pegou "+x.name);}
   void Joga2(Vector3 alvo,int mira=26,int depois=34){for(int i=0;i<mira;i++)Quadro(alvo,null,false);Clica("Pegar",alvo);for(int i=0;i<depois;i++)Quadro(alvo,null,false);}
   void Tiro2(Vector3 alvo,int mira=20,int depois=14){for(int i=0;i<mira;i++)Quadro(alvo,null,false);Clica("Bater",alvo);for(int i=0;i<depois;i++)Quadro(alvo,null,false);}
   Vector3 Meio2(Breakable x)=>x.GetComponent<BoxCollider>().bounds.center;Vector3 Perto2(Breakable x,float dist){var m=x.transform.position;return Alcance(pc).Where(c=>Mira(pc,x,new HashSet<(int,int)>{c},out _,out _,true)>0).Select(c=>new Vector3(c.Item1*P,0,c.Item2*P)).OrderBy(q=>MathF.Abs(Plano(q-m)-dist)).First();}
   oculto=true;Quebra(Acha("Porta_madeira"));Corta(new Vector3(-1.2f,0,-2.6f),new Vector3(-1.2f,1.2f,0));for(int i=0;i<420;i++)Quadro(new Vector3(-1.2f,1.2f,0),null,false);
   // 1. escritorio: uma cadeira na mesa do lado
   foreach(var x in Todos<Breakable>().Where(x=>x.name is "Cadeira" or "Computador"or "Tv" or "Mesa" or "Escrivaninha"&&x.transform.position.x is >-6 and <6&&x.transform.position.z>-5))Console.WriteLine($"    {x.name} {x.transform.position}");
   var cad=Todos<Breakable>().Where(x=>x.name=="Cadeira"&&x.transform.position.z>-4.5f).OrderBy(x=>Plano(x.transform.position-pc.transform.position)).First();var pc1=Perto2(cad,1.5f);Corta(pc1+(pc1-cad.transform.position).normalized*.0f,cad.transform.position+Vector3.up*.7f);for(int i=0;i<3;i++)Quadro(cad.transform.position+Vector3.up*.7f,null,false);oculto=false;Para(cad.transform.position+Vector3.up*.7f,24);Pega2(cad,pc1);var tv=Todos<Breakable>().Where(x=>x.name=="Computador"&&x!=cad&&!x.morto&&x.transform.position.z>-4.5f).OrderByDescending(x=>Plano(x.transform.position-pc.transform.position)).First();Joga2(Meio2(tv),34,40);
   // 2. corredor: um objeto na porta de vidro do servidor
   oculto=true;var pl=Todos<Breakable>().Where(x=>x.IsLight&&x.CanBePickedUp&&x.name=="Cadeira").OrderBy(x=>Plano(x.transform.position-pc.transform.position)).First();{var q=Perto2(pl,1.4f);Corta(q,pl.transform.position+Vector3.up*.6f);Pega2(pl,q);}Corta(new Vector3(-7.2f,0,-6.4f),new Vector3(-10,1.3f,-4.6f));for(int i=0;i<4;i++)Quadro(new Vector3(-10,1.3f,-4.6f),null,false);oculto=false;Vai(new Vector3(-9.7f,0,-7f),new Vector3(-10,1.3f,-4.6f),110);Joga2(new Vector3(-10,1.25f,-4.6f),10,46);
   // 3. sala do cofre: a pistola na parede
   oculto=true;Quebra(Acha("Porta_aco"));arma.AddBullets(12);for(int i=0;i<230;i++)Quadro(new Vector3(-10,1.3f,-4.6f),null,false);var pla=new Vector3(6.35f,1.55f,-2);Corta(new Vector3(9.6f,0,-2.6f),pla);for(int i=0;i<4;i++)Quadro(pla,null,false);oculto=false;Para(pla,16);n=0;while(!arma.Owned&&n++<200)Quadro(pla,new Vector3(6.9f,0,-2),false);for(int i=0;i<30;i++)Quadro(new Vector3(6.3f,1.9f,1),new Vector3(8f,0,-2.6f),false);
   var qd=B("Quadro",6.3f,1);Vai(new Vector3(8.6f,0,-2.4f),Meio2(qd),60);Tiro2(Meio2(qd),16,26);var q2=B("Quadro",14,1);Tiro2(Meio2(q2),60,24);
   // 4. do corredor, pela porta quebrada: racks do servidor; recarrega
   oculto=true;Corta(new Vector3(-9.2f,0,-6.9f),new Vector3(-13.2f,1.1f,-1.5f));for(int i=0;i<30;i++)Quadro(new Vector3(-10.1f,1.1f,2),null,false);oculto=false;var sv=B("Servidor",-10,2);for(int k=0;k<4;k++)Tiro2(Meio2(sv)+new Vector3(k%2*.2f-.1f,.15f*(k%3),0),k==0?14:6,22);for(int i=0;i<110;i++)Quadro(Meio2(sv),null,false);
   // 5. o chefe: cai com uma cadeira
   oculto=true;Quebra(B("Gerador",-10,-11.6f));Quebra(sv);InputAction.novos.Add("Trocar");n=0;while((!bb.OnGuard||Campo<GameObject>(hud,"speech").activeSelf)&&n++<3600)Quadro(new Vector3(-10,1.3f,-4.6f),null,false);for(int i=0;i<2;i++)bh.TakeHit(1);var cad3=Todos<Breakable>().Where(x=>x.IsLight&&x.CanBePickedUp&&x.name.StartsWith("Cadeira")).OrderBy(x=>Plano(x.transform.position-new Vector3(10,0,-6))).First();{var q=Perto2(cad3,1.4f);Corta(q,cad3.transform.position+Vector3.up*.5f);Pega2(cad3,q);}Vector3 R3(float y=1.3f)=>bb.transform.position+Vector3.up*y;Corta(new Vector3(10,0,-3.4f),R3());for(int i=0;i<4;i++)Quadro(R3(),null,false);oculto=false;Joga2(R3(),24,4);for(int i=0;i<90;i++)Quadro(R3(bh.IsStunned?.4f:1.2f),null,false);Console.WriteLine($"    chefe caido: {bh.IsStunned}");
  }else if(luta){var bb=Um<BossBrain>();var b=bb.transform;var an=Campo<Animator>(bb,"animator");var bh=Um<BossHealth>();var g=Um<GameManager>();var cofre=B("Cofre",10,2.4f);Vector3 R(float y=1.3f)=>b.position+new Vector3(0,y,0);int n;var fl=Campo<GameObject>(hud,"speech");
   // foge do soco e do que voa, e bate no resto do tempo, ate dar a hora
   void Troca(Func<bool> ate,int max){n=0;float lado=1;bool voava=false;while(!ate()&&n++<max){var eu=pc.transform.position;var de=eu-b.position;de.y=0;float d=de.magnitude;de=de.normalized;var voa=Todos<ThrownItem>().Any(t=>Campo<bool>(t,"flying"));if(voa&&!voava)lado=eu.z<-6.1f?1:-1;voava=voa;
    Vector3 Meio(Vector3 p)=>new(p.x,0,-6.1f);Vector3? ir=voa&&d>2.2f?new Vector3(eu.x,0,-6.1f+lado*.85f):an.estado=="Socar"&&an.tempo is >.1f and <.42f?Meio(eu+de*1.5f):d>3.2f?Meio(eu):d>1.85f||d<1.5f?Meio(b.position+de*1.7f):null;Quadro(R(1.25f),ir,d<2.05f);}}
   oculto=true;at.PickUp(Tool.Sledgehammer);foreach(var x in Portas3)Quebra(Acha(x));Quebra(B("Gerador",-10,-11.6f));Quebra(B("Servidor",-10,2));Corta(new Vector3(4.6f,0,-9.4f),new Vector3(4.6f,1.4f,-7));n=0;while((!bb.OnGuard||fl.activeSelf)&&n++<3000)Quadro(new Vector3(4.6f,1.4f,-7),null,false);for(int i=0;i<500;i++)Quadro(new Vector3(4.6f,1.4f,-7),null,false);
   // o ultimo ponto vital cai, a empresa apaga e ele levanta
   for(int i=0;i<3;i++)bh.TakeHit(4);for(int i=0;i<260;i++)Quadro(new Vector3(4.6f,1.4f,-7),null,false);while(!bh.Ready)Quadro(new Vector3(4.6f,1.4f,-7),null,false);for(int i=0;i<3;i++)bh.TakeHit(4);Poe(cofre,"toughness",9);{Mira(pc,cofre,Alcance(pc),out var p,out var d,true);p=new Vector3(10.2f,0,.7f);var o=new Vector3(10.1f,1.1f,2.4f);Corta(p,o);for(int i=0;i<4;i++)Quadro(o,p,false);oculto=false;n=0;while(!cofre.morto&&n++<300)Quadro(o,p,true);if(!cofre.morto)throw new Exception("filme: o cofre nao caiu a tempo");}
   n=0;while(!fl.activeSelf&&n++<200)Quadro(R(.5f),new Vector3(10.3f,0,-1.2f),false);while(!bh.Ready&&n++<400)Quadro(R(1.1f),new Vector3(10.2f,0,-1.6f),false);
   // recua para o corredor com ele atras
   n=0;while(pc.transform.position.z>-5.6f&&n++<200)Quadro(R(1.3f),new Vector3(10f,0,-5.9f),false);while(pc.transform.position.x>2.6f&&n++<900){var voa=Todos<ThrownItem>().Any(t=>Campo<bool>(t,"flying"));Quadro(b.position.z>-4.4f?new Vector3(10,1.4f,-4.6f):R(1.3f),new Vector3(MathF.Max(2.4f,pc.transform.position.x-1),0,voa?-6.9f:-6.1f),false);}
   Troca(()=>bh.Health<=36,900);oculto=true;while(bh.Health>12&&bh.Ready){Troca(()=>false,30);if(bh.Health>12)bh.TakeHit(4);}oculto=false;Troca(()=>g.State==GameState.Won,900);if(g.State!=GameState.Won)throw new Exception("filme: ele nao caiu");
   for(int i=0;i<100;i++)Quadro(R(.35f),null,false);for(int i=0;i<330;i++)Quadro(null,null,false);
  }else if(defesa){var bb=Um<BossBrain>();var b=bb.transform;var an=Campo<Animator>(bb,"animator");var bh=Um<BossHealth>();var vida=Um<PlayerHealth>();var cofre=B("Cofre",10,2.4f);Vector3 R(float y=1.25f)=>b.position+new Vector3(0,y,0);int n;
   bool Voa()=>Todos<ThrownItem>().Any(t=>Campo<bool>(t,"flying"));
   // chega perto e bate no chefe ate ele cair
   void Derruba(){n=0;while(!bh.IsStunned&&n++<900){var de=pc.transform.position-b.position;de.y=0;Quadro(R(1.2f),de.magnitude>1.75f||de.magnitude<1.4f?b.position+de.normalized*1.6f:null,de.magnitude<2f);}}
   // do lugar mais perto de onde o jogador ja esta
   (Vector3,Vector3) Lado(){Mira(pc,cofre,Alcance(pc),out var p,out var d,true);var f=new Vector3(d.x,0,d.z).normalized;return (p+f*.25f,new Vector3(p.x,1.65f,p.z)+d*1.6f);}
   oculto=true;at.PickUp(Tool.Sledgehammer);foreach(var x in Portas3)Quebra(Acha(x));Quebra(B("Gerador",-10,-11.6f));Quebra(B("Servidor",-10,2));Corta(new Vector3(4.6f,0,-9.4f),new Vector3(4.6f,1.4f,-7));n=0;while(!bb.OnGuard&&n++<3000)Quadro(new Vector3(4.6f,1.4f,-7),null,false);for(int i=0;i<60;i++)Quadro(new Vector3(4.6f,1.4f,-7),null,false);
   Corta(new Vector3(10,0,-5.8f),new Vector3(9.4f,1.2f,1.6f));for(int i=0;i<3;i++)Quadro(new Vector3(9.4f,1.2f,1.6f),null,false);oculto=false;
   // o primeiro arremesso acerta, do segundo ele desvia
   n=0;int h=vida.Health;while(vida.Health==h&&n++<420)Quadro(R(1.4f),new Vector3(10.3f,0,-3.1f),false);Para(R(1.3f),25);n=0;while(!Voa()&&n++<260)Quadro(R(1.4f),new Vector3(10.6f,0,-3.1f),false);while(Voa()&&n++<400)Quadro(R(1.4f),new Vector3(8.4f,0,-3.2f),false);Para(R(1.3f),20);
   // bate no cofre blindado e leva um soco
   {var (p,o)=Lado();h=vida.Health;n=0;bool viu=false;at.HitShield+=()=>viu=true;while(!viu&&n++<300)Quadro(o,p,(pc.transform.position-p).magnitude<1.6f);for(int i=0;i<24;i++)Quadro(o,p,false);while(vida.Health==h&&n++<700)Quadro(R(1.3f),null,false);Para(R(1.2f),12);}
   Derruba();Para(R(.3f),45);{var (p,o)=Lado();n=0;while(!cofre.Locked&&n++<400)Quadro(o,p,(pc.transform.position-p).magnitude<.5f);}n=0;while(!bh.Ready&&n++<200)Quadro(R(.9f),pc.transform.position+(pc.transform.position-b.position).normalized*.5f,false);
   // sem vida: desmaia e acorda na recepcao
   oculto=true;Corta(new Vector3(10.3f,0,-3.1f),R(1.3f));while(vida.Health>15)vida.TakeHit(5);n=0;while(!(an.estado=="Arremessar"&&an.tempo<.1f)&&n++<900)Quadro(R(1.35f),new Vector3(10.3f,0,-3.1f),false);oculto=false;n=0;while(!vida.IsDown&&n++<300)Quadro(R(1.35f),null,false);while(vida.IsDown&&n++<600)Quadro(null,null,false);Para(new Vector3(2.5f,1.5f,-7.6f),150);
   // o ultimo tombo
   oculto=true;for(int i=0;i<150;i++)Quadro(new Vector3(2.5f,1.5f,-7.6f),null,false);Corta(new Vector3(9.7f,0,-.4f),R());Poe(cofre,"toughness",13);for(int i=0;i<30;i++)Quadro(R(),null,false);Derruba();{var (p,o)=Lado();Corta(p,o);for(int i=0;i<40;i++)Quadro(o,p,false);oculto=false;n=0;while(!cofre.morto&&n++<500)Quadro(o,p,true);Para(new Vector3(o.x,.8f,o.z),70);}Para(R(.4f),130);
  }else if(chegada){var bb=Um<BossBrain>();var b=bb.transform;oculto=true;at.PickUp(Tool.Sledgehammer);Quebra(B("Grade",-10,-7.6f));Quebra(B("Porta_aco",10,-4.6f));Corta(new Vector3(-10,0,-9.4f),new Vector3(-10,.8f,-11.6f));for(int i=0;i<330;i++)Quadro(new Vector3(-10,.8f,-11.6f),null,false);
   // gerador: ultimos golpes, a luz falha, a sirene toca e o chefe ameaca
   Ataca(B("Gerador",-10,-11.6f),new Vector3(-10,0,-9.6f),1);Para(new Vector3(-10,.9f,-11.4f),50);Para(new Vector3(-6.2f,2.35f,-11f),150);Vai(new Vector3(-9.9f,0,-6.9f),new Vector3(-10f,1.5f,-5f),300,.3f);Vai(new Vector3(-8.4f,0,-6.1f),new Vector3(4f,1.6f,-6.1f),300,.3f);{var fl=Campo<GameObject>(hud,"speech");int e=0;while(!fl.activeSelf&&e++<240)Quadro(new Vector3(4f,1.6f,-6.1f),new Vector3(-6f,0,-6.1f),false);while(fl.activeSelf)Quadro(new Vector3(4f,1.6f,-6.1f),new Vector3(-6f,0,-6.1f),false);}
   // cofre: cai o segundo, o elevador abre e ele sai pedindo calma
   oculto=true;Corta(new Vector3(10,0,.6f),new Vector3(10,1f,2.4f));for(int i=0;i<4;i++)Quadro(new Vector3(10,1f,2.4f),null,false);oculto=false;Ataca(B("Cofre",10,2.4f),new Vector3(10,0,.8f),1);Para(new Vector3(10,1f,2f),14);Vai(new Vector3(10,0,-5.7f),new Vector3(10f,1.4f,-7f),400,.4f);
   int n=0;while(b.position.x>12.6f&&n++<600)Quadro(new Vector3(14,1.35f,-6.1f),new Vector3(9.7f,0,-6.9f),false);while(b.position.x>7.2f&&n++<900)Quadro(b.position+new Vector3(0,1.4f,0),new Vector3(9.4f,0,-7f),false);while(b.position.x>2f&&n++<1400)Quadro(b.position+new Vector3(0,1.3f,0),null,false);Para(b.position+new Vector3(-3,1.3f,0),30);
  }else if(comChefe){var bb=Um<BossBrain>();var b=bb.transform;var an=Campo<Animator>(bb,"animator");Vector3 R(float y=1.3f)=>b.position+new Vector3(0,y,0);oculto=true;at.PickUp(Tool.Sledgehammer);Corta(new Vector3(9.6f,0,-6.5f),new Vector3(14,1.3f,-6.1f));for(int i=0;i<20;i++)Quadro(new Vector3(14,1.25f,-6.1f),null,false);
   Quebra(B("Cofre",10,2.4f));for(int i=0;i<4;i++)Quadro(new Vector3(14,1.25f,-6.1f),null,false);Quebra(B("Gerador",-10,-11.6f));oculto=false;
   // o elevador abre e ele sai; o jogador recua para a recepcao sem tirar o olho dele
   int n=0;while(b.position.x>12.4f&&n++<400)Quadro(R(),null,false);while(b.position.x>5.2f&&n++<700)Quadro(R(),pc.transform.position.x>2.9f?new Vector3(2.4f,0,-6.6f):new Vector3(2.4f,0,-8.6f),false);while(b.position.x>.6f&&n++<900)Quadro(R(),new Vector3(2.4f,0,-8.6f),false);
   // vai atras dele ate a porta do servidor
   while(b.position.x>-9f&&n++<1500)Quadro(R(1.1f),b.position.x>-6.5f?new Vector3(MathF.Max(-7.3f,b.position.x+2.3f),0,-6.9f):new Vector3(-7.7f,0,-6.95f),false);while(Todos<Breakable>().Any(x=>x.name=="Porta_vidro")&&n++<1900)Quadro(new Vector3((b.position.x-10)/2,1.3f,-5.2f),new Vector3(-7.8f,0,-6.95f),false);
   for(int i=0;i<55;i++)Quadro(new Vector3(-10,1f,-4.6f),null,false);while((b.position-new Vector3(-11.6f,0,1f)).magnitude>.2f&&n++<2600)Quadro(R(1.1f),b.position.z<-1.5f?null:pc.transform.position.x>-9.6f&&pc.transform.position.z<-5.4f?new Vector3(-10,0,-6.2f):new Vector3(-10,0,-2f),false);
   for(int i=0;i<110;i++)Quadro(R(1.15f),new Vector3(-10f,0,-2f),false);
  }else if(mapa){
   // gira parado na recepcao
   Para(new Vector3(2.5f,1.5f,-7.6f),30);Para(new Vector3(-1.9f,1.4f,-12.2f),52);Para(new Vector3(6.9f,1.4f,-11.8f),74);
   Ataca(B("Mesa_centro",4.7f,-11.3f),new Vector3(3.5f,0,-11.8f));
   // corredor ate o servidor
   Vai(new Vector3(2.5f,0,-8.4f),new Vector3(2.5f,1.5f,-4.7f),300,.4f);Vai(new Vector3(1.6f,0,-6.1f),new Vector3(-14f,1.4f,-6.1f),300,.5f);Vai(new Vector3(-8.9f,0,-6.1f),new Vector3(-14f,1.4f,-6.1f),500,.4f);
   Ataca(B("Porta_vidro",-10,-4.6f),new Vector3(-10,0,-6.2f));Vai(new Vector3(-10.1f,0,-.3f),new Vector3(-10.1f,1.2f,2),200,.3f);Ataca(B("Servidor",-10,2),new Vector3(-10.1f,0,.3f),1);Para(new Vector3(-10.1f,1.1f,1.8f),50);
   // meia volta e gerador
   Vai(new Vector3(-10,0,-5.6f),new Vector3(-10,1.4f,-7.6f),400,.3f);Ataca(B("Grade",-10,-7.6f),new Vector3(-10,0,-6f));Vai(new Vector3(-10,0,-9.2f),new Vector3(-10,.8f,-11.6f),200,.3f);Ataca(B("Gerador",-10,-11.6f),new Vector3(-10,0,-9.6f),1);Para(new Vector3(-10,.9f,-11.3f),40);
   // vira para o corredor: o mapa da meia volta
   Para(new Vector3(-9.4f,1.4f,-4.6f),90);
  }else{
  // recepcao
  Para(new Vector3(.6f,1.75f,-7.7f),70);Ataca(B("Balcao",0,-9),new Vector3(.4f,0,-10.8f));Para(new Vector3(-.2f,.5f,-9.4f),42);
  // corredor
  Vai(new Vector3(2.5f,0,-9.8f),new Vector3(2.5f,1.6f,-4.7f),300,.3f);Ataca(B("Quadro",2.5f,-4.7f),new Vector3(2.5f,0,-6.2f));Para(new Vector3(2.6f,.7f,-4.9f),20);
  // copa
  Corta(new Vector3(10.5f,0,-8.2f),new Vector3(10.2f,1.1f,-14));Para(new Vector3(10.4f,1.1f,-14),46);Ataca(B("Geladeira",11.4f,-14.1f),new Vector3(10.9f,0,-12.8f));Para(new Vector3(11.3f,.4f,-13.6f),26);Ataca(B("Prateleira",9.4f,-14.5f),new Vector3(9.9f,0,-13.2f));Para(new Vector3(9.5f,1.1f,-14.3f),24);
  // administrativo
  Corta(new Vector3(-.2f,0,-6.7f),new Vector3(0,1.5f,-4.6f));Para(new Vector3(0,1.5f,-4.6f),16);Ataca(B("Porta_madeira",0,-4.6f),new Vector3(0,0,-6f));Vai(new Vector3(0,0,-5f),new Vector3(0,1.3f,3),60);Para(new Vector3(0,1.3f,3),24);
  // servidor, com o extintor
  Corta(new Vector3(-10,0,-6.9f),new Vector3(-10,1.4f,-4.6f));at.PickUp(Tool.Extinguisher);Para(new Vector3(-10,1.4f,-4.6f),24);Ataca(B("Porta_vidro",-10,-4.6f),new Vector3(-10,0,-6.2f));Vai(new Vector3(-10.1f,0,-.3f),new Vector3(-10.1f,1.2f,2),200,.3f);Ataca(B("Servidor",-10,2),new Vector3(-10.1f,0,.3f),2);Para(new Vector3(-10.1f,.9f,1.8f),40);
  // gerador, com a marreta
  Corta(new Vector3(-10,0,-5.2f),new Vector3(-10,1.4f,-7.6f));at.PickUp(Tool.Sledgehammer);Para(new Vector3(-10,1.4f,-7.6f),24);Ataca(B("Grade",-10,-7.6f),new Vector3(-10,0,-6f));Vai(new Vector3(-10,0,-9.2f),new Vector3(-10,.8f,-11.6f),200,.3f);Ataca(B("Gerador",-10,-11.6f),new Vector3(-10,0,-9.6f),1);Para(new Vector3(-10,.6f,-11.3f),30);
  // cofre
  Corta(new Vector3(10,0,-6.8f),new Vector3(10,1.3f,-4.6f));Para(new Vector3(10,1.3f,-4.6f),16);Ataca(B("Porta_aco",10,-4.6f),new Vector3(10,0,-6f));Vai(new Vector3(10,0,.4f),new Vector3(10,1f,2.4f),260,.3f);Ataca(B("Cofre",10,2.4f),new Vector3(10,0,.8f),1);Para(new Vector3(10,.7f,2.1f),190);}
  int Quando(float t){int m=-1;foreach(var (q,v) in tempos)if(q>=t-.02f){if(q-t<.05f)m=v;break;}return m;}
  sb.Append("],\"sons\":[").Append(string.Join(",",AudioSource.lista.Select(x=>(x,v:Quando(x.t))).Where(x=>x.v>=0).Select(x=>$"[{N(x.v/30f)},{S(x.x.n)},{V(x.x.p)},{N(x.x.v)}]"))).Append("],\"fontes\":[").Append(string.Join(",",fontes.Select(f=>$"{{\"som\":{S(f.Key.Item1.clip?.name??"")},\"v\":{f.Value.v},\"pula\":{N(f.Value.off)},\"loop\":{(f.Key.Item1.loop?1:0)},\"vols\":[{string.Join(",",f.Value.vols)}]}}"))).Append("]}");File.WriteAllText(arq,sb.ToString());Console.WriteLine($"filme: {nq} quadros, {vis} visiveis ({vis/30f:F1} s), {AudioSource.lista.Count} sons, ferramenta {at.Current}, {Texto("damageText")}, {Texto("vitalsText")}");}

 static string Raiz="Assets/Jogo";
 static readonly string Aqui=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,".."))+"/";   // a pasta fake
 static int Main(string[] a){CultureInfo.CurrentCulture=new CultureInfo("pt-BR");string jogo=Path.GetFullPath(Aqui+"../../Assets/Jogo"),json=Aqui+"modelos.json";Directory.CreateDirectory("proj");Directory.SetCurrentDirectory("proj");if(Directory.Exists("Assets"))Directory.Delete("Assets",true);
  Console.WriteLine("== montagem");Harness.Carrega(json,jogo,Raiz);Monta();
  foreach(var d in EditorUtility.dialogos)Console.WriteLine("  dialogo: "+d.Replace("\n"," / "));
  int Conta(string p)=>AssetDatabase.db.Keys.Count(k=>k.StartsWith(Raiz+"/"+p+"/"));
  Console.WriteLine($"  prefabs {Conta("Prefabs")}, materiais {Conta("Materiais")}; build: {string.Join(", ",EditorBuildSettings.scenes.Select(s=>s.path))}; luzes {Todos<Light>().Count}; objetos {Mundo.raizes.Sum(r=>r.GetComponentsInChildren<Transform>(true).Length)}");
  var ur=(UnityEngine.Rendering.Universal.UniversalRendererData)((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline).rendererDataList[0];Ok(ur.renderingMode==UnityEngine.Rendering.Universal.RenderingMode.ForwardPlus,"muitas luzes ligadas");
  Ok(Debug.erros==0,"nenhum campo faltando no montador");foreach(var p in Harness.problemas.Distinct().Where(p=>!p.EndsWith("[vazio]")).Take(12))Console.WriteLine("  ref "+p);var ng=Harness.problemas.Count(p=>p.StartsWith("NAO GRAVADO"));Ok(ng==0,$"mudancas que o Unity descartaria ao salvar: {ng}");Ok(!Harness.problemas.Any(p=>p.StartsWith("PERDE")),"nenhuma referencia se perde");
  if(!(a.Length>1&&(a[0]=="chefe"||a[0] is "chegada" or "luta" or "arremesso" or "pistola" or "raiva" or "provas" or "cenario"||a[0].StartsWith("defesa"))))Exporta(Aqui+"cena.json");if(a.Length>0&&a[0]=="cena")return falhas;
  // foto arquivo x z yaw pitch [quebrar,nomes] [opcoes do mapa: gira centro zoom]
  if(a.Length>0&&a[0]=="foto"){var I=CultureInfo.InvariantCulture;Harness.Abre(3);Harness.Quadro();var pj=Um<PlayerController>();if(a.Length>6&&a[6]!="-")foreach(var nome in a[6].Split(','))foreach(var b in Todos<Breakable>().Where(b=>b.name==nome))if(!b.IsBroken)Quebra(b);if(a.Length>7){var mm=Um<Minimap>();Poe(mm,"rotate",a[7]=="1");Poe(mm,"keepPlayerCentered",a[8]=="1");Poe(mm,"zoom",float.Parse(a[9],I));}
   pj.transform.position=new Vector3(float.Parse(a[2],I),0,float.Parse(a[3],I));pj.transform.rotation=Quaternion.Euler(0,float.Parse(a[4],I),0);Poe(pj,"pitch",float.Parse(a[5],I));for(int i=0;i<20;i++)Harness.Quadro();Exporta(Aqui+""+a[1]);return falhas;}
  if(a.Length>0&&a[0]=="chefe"){Chefe(a.Length>1?a[1]:"");Console.WriteLine(falhas==0?"CHEFE CERTO":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="chegada"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"0","1","2","extra"})Chegada(p);Console.WriteLine(falhas==0?"CHEGADA CERTA":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="defesa"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"0","1","2","regras","fim"})Defesa(p);Console.WriteLine(falhas==0?"DEFESA CERTA":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="arremesso"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"pega","alvos","chefe","0","1"})Arremesso(p);Console.WriteLine(falhas==0?"ARREMESSO CERTO":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="raiva"){CharacterController.corpo=true;foreach(var p in a.Length>1?new[]{a[1]}:new[]{"encher","portas","sorteio","chefe","luta"})Raivas(p);Console.WriteLine(falhas==0?"RAIVA CERTA":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="provas"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"pasta","finais","sorteio0","sorteio1","partida"})ProvasT(p);Console.WriteLine(falhas==0?"PROVAS CERTAS":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="provas-foto"){FotosProvas();return falhas;}
  if(a.Length>0&&a[0]=="raiva-foto"){CharacterController.corpo=true;FotosRaiva();return falhas;}
  if(a.Length>0&&a[0]=="cenario"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"mira","cabeca","ar","luminarias","extintores","chefe","fumaca","escuro","partida"})Cenario(p);Console.WriteLine(falhas==0?"CENARIO CERTO":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="pistola"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"pega","partes","tiro","chefe"})Pistola(p);Console.WriteLine(falhas==0?"PISTOLA CERTA":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="cenario-foto"){FotosCenario();return falhas;}
  if(a.Length>0&&a[0]=="pistola-foto"){FotosPistola();return falhas;}
  if(a.Length>0&&a[0]=="arremesso-foto"){FotosArremesso();return falhas;}
  if(a.Length>0&&a[0]=="luta-foto"){FotosLuta();return falhas;}
  if(a.Length>0&&a[0]=="luta"){foreach(var p in a.Length>1?new[]{a[1]}:new[]{"0","1","2","cantos40","cantos50","fuga","desmaio","tres"})Luta(p);Console.WriteLine(falhas==0?"LUTA CERTA":"FALHAS: "+falhas);return falhas;}
  if(a.Length>0&&a[0]=="chefe-foto"){FotosChefe();return falhas;}
  if(a.Length>0&&a[0]=="defesa-foto"){FotosDefesa();return falhas;}

  if(a.Length>0&&a[0]=="filme"){Filme(Aqui+"filme.json",a.Length>1&&a[1]=="mapa",a.Length>1&&a[1]=="chefe",a.Length>1&&a[1]=="chegada",a.Length>1&&a[1]=="defesa",a.Length>1&&a[1]=="luta",a.Length>1&&a[1]=="armas",a.Length>1&&a[1]=="raiva",a.Length>1&&a[1]=="provas",a.Length>1&&a[1]=="pistola",a.Length>1&&a[1]=="cenario");return falhas;}
  Console.WriteLine("== montar de novo");EditorUtility.dialogos.Clear();int pf=Conta("Prefabs"),mt=Conta("Materiais");Monta();Ok(EditorUtility.dialogos[0].StartsWith("Montar de novo?")&&Conta("Prefabs")==pf&&Conta("Materiais")==mt&&EditorBuildSettings.scenes.Length==2,"pergunta antes e nada duplica");
  Console.WriteLine("== fisica");Fisicas();if(a.Length>0&&a[0]=="fisica")return falhas;
  if(a.Length>0&&a[0]=="mapa"){Mapa();return falhas;}Console.WriteLine("== historia");Historia();Console.WriteLine("== partida completa");Partida(1,true);Partida(2,false);
  Console.WriteLine("== mapa");Mapa();if(a.Length>0&&a[0]=="mapa")return falhas;Console.WriteLine("== apoio");Apoio();Console.WriteLine("== mouse");Mouse();Console.WriteLine("== pontos vitais com chefe");Vitais();if(!(a.Length>0&&a[0]=="semchefe")){Console.WriteLine("== chefe");Chefe();}
  Console.WriteLine(falhas==0?"TUDO CERTO":"FALHAS: "+falhas);return falhas;}
}
