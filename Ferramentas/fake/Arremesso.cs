// Testes do que o jogador pega e arremessa: cada objeto leve, os alvos, o chefe e os casos chatos.
using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using UnityEngine.UI;using UnityEngine.InputSystem;using UnityEngine.AI;
static partial class Teste{
 static void Aperta(string a){InputAction.novos.Add(a);Harness.Quadro();}
 static void Mirando(PlayerController pc,Vector3 de,Vector3 alvo)=>Olha(pc,de,(alvo-(de+Vector3.up*1.65f)).normalized);
 static ThrownItem NaMao(PlayerGrab gr)=>Campo<ThrownItem>(gr,"held");
 static bool Punhos(){var h=Um<HandsView>();return Campo<Transform>(h,"rightHand").gameObject.activeSelf&&Campo<Transform>(h,"leftHand").gameObject.activeSelf;}
 static string Aviso2()=>Campo<GameObject>(Um<GameHud>(),"messageBox").activeSelf?Texto("messageText"):"";
 // chega perto, mira e pega
 static bool Pega(PlayerController pc,Breakable b){if(Um<PlayerAttack>().GunOut){Aperta("Trocar");Quadros(20);}   // com a pistola na mao, o botao direito mira
  if(Mira(pc,b,Alcance(pc),out var p,out var d,true)==0)return false;Olha(pc,p,d);Harness.Quadro();Aperta("Pegar");Quadros(12);if(!Um<PlayerGrab>().Holding){Physics.SphereCast(p+Vector3.up*1.65f,.2f,d,out var h,2,GameLayers.HittableMask,QueryTriggerInteraction.Ignore);Console.WriteLine($"    nao pegou {b.name} de {p}: acertou {(h.collider==null?"nada":h.collider.name)} em {h.distance:F2}, jogador em {pc.transform.position}, leve {b.IsLight} livre {b.CanBePickedUp} morto {b.morto}");}return Um<PlayerGrab>().Holding;}
 static Breakable Leve(PlayerController pc)=>Todos<Breakable>().First(b=>b.IsLight&&b.CanBePickedUp&&Mira(pc,b,Alcance(pc),out _,out _,true)>0);
 // parede entre a camera e o ponto?
 static bool Tapado(Vector3 a,Vector3 b)=>Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);

 static void Arremesso(string parte){switch(parte){case "pega":PegaTudo();break;case "alvos":Alvos();break;case "chefe":NoChefe();break;default:Direcoes(int.Parse(parte));break;}}

 // cada objeto leve do andar: pega, segura sem tapar a mira, arremessa, quebra e conta
 static void PegaTudo(){ZeraMapa();Harness.Abre(500);Harness.Quadro();foreach(var p in Portas3.Append("Porta_madeira"))Quebra(Acha(p));Um<LockedDoor>().Unlock();var pc=Um<PlayerController>();var gr=Um<PlayerGrab>();var at=Um<PlayerAttack>();var g=Um<GameManager>();var mm=Um<Minimap>();var ld=Um<LockedDoor>();pc.transform.position=ld.transform.position+new Vector3(0,0,1);Quadros(80);
  int leves=Todos<Breakable>().Count(b=>b.IsLight),n=0,total=g.Total;var fora=new List<string>();var ruins=new List<string>();var tipos=new Dictionary<string,string>();float maior=0;
  while(true){var b=Todos<Breakable>().Where(x=>x.IsLight&&!x.IsBroken&&!fora.Contains(Onde(x)+x.transform.position)).OrderBy(x=>Plano(x.transform.position-pc.transform.position)).FirstOrDefault();if(b==null)break;string nome=b.name;int preco=b.Price,antes=g.Damage,marcas=Marcas(mm).Count;
   if(!Pega(pc,b)){fora.Add(Onde(b)+b.transform.position);continue;}n++;var it=NaMao(gr);var olho=pc.transform.position+Vector3.up*1.65f;var half=Campo<Vector3>(it,"half");var c=Campo<Transform>(pc,"cam");
   var topo=c.InverseTransformPoint(it.transform.TransformPoint(Campo<Vector3>(it,"middleOffset")));bool livre=topo.y+half.y<-.1f&&topo.z-half.z>.3f;maior=MathF.Max(maior,topo.z+half.z);if(!livre||!Punhos()||it.GetComponentsInChildren<Collider>().Any(k=>k.enabled)||!at.HandsFull)ruins.Add(nome+" na mao: "+topo);
   if(!tipos.ContainsKey(nome))tipos[nome]=$"{half.x*2:F2}x{half.y*2:F2}x{half.z*2:F2}";
   Poe(pc,"pitch",0f);Aperta("Pegar");int q=0;while(!b.morto&&q++<240)Harness.Quadro();if(!b.morto||g.Damage<antes+preco||gr.Holding||at.HandsFull||Marcas(mm).Count>=marcas)ruins.Add(nome+" depois");Quadros(25);if(at.Current==Tool.Hands!=Punhos())ruins.Add(nome+" maos");}
  Ok(n>=30&&fora.Count==0&&ruins.Count==0,$"{n} de {leves} objetos leves pegos e arremessados; fora de alcance: {string.Join(", ",fora)}; ruins: {string.Join(", ",ruins.Take(5))}");foreach(var (k,v) in tipos)Console.WriteLine($"    {k} {v}");
  Console.WriteLine($"    vai ate {maior:F2} m na frente da camera; inteiros {g.Remaining} de {total}");
  var pesado=Todos<Breakable>().First(b=>!b.IsLight&&!b.Locked&&Mira(pc,b,Alcance(pc),out _,out _,true)>0);Mira(pc,pesado,Alcance(pc),out var pp,out var dd,true);Olha(pc,pp,dd);Harness.Quadro();Aperta("Pegar");Harness.Quadro();Ok(!gr.Holding&&Aviso2()=="Pesado demais para levantar"&&!pesado.morto,$"{pesado.name} nao levanta: {Aviso2()}");}

 // vidro, aço, blindagem, mesa, ponto vital, dica da mira, clique e Esc
 static void Alvos(){Robo Novo(int s){ZeraMapa();Harness.Abre(s);Harness.Quadro();var r=new Robo();r.pc.transform.position=new Vector3(4.6f,0,-9.4f);Harness.Quadro();return r;}
  bool Joga(Robo r,Vector3 de,Breakable alvo,string botao="Pegar"){var gr=Um<PlayerGrab>();if(!gr.Holding&&!Pega(r.pc,Leve(r.pc)))return false;var it=NaMao(gr);Mirando(r.pc,de,alvo.GetComponent<BoxCollider>().bounds.center);Harness.Quadro();Aperta(botao);int q=0;while(!(it==null||it.morto)&&q++<240)Harness.Quadro();return q<240;}
  var r=Novo(510);var gr=Um<PlayerGrab>();var ah=Um<AimHud>();var caixa=Campo<GameObject>(ah,"promptBox");var ponto=Campo<Image>(ah,"dot");var branco=ponto.color;string Dica()=>caixa.activeSelf?Campo<Text>(ah,"prompt").text:"";
  Ok(Dica()==""&&ponto.transform.localScale.x==1,"nada na mira: ponto branco, sem texto");var lv=Leve(r.pc);Mira(r.pc,lv,Alcance(r.pc),out var p,out var d,true);Olha(r.pc,p,d);Quadros(2);Ok(gr.CanGrab&&Dica()=="Botão direito pega"&&ponto.transform.localScale.x>1.5f&&ponto.color.b<branco.b,$"{lv.name} na mira: ponto dourado, {Dica()}");
  Aperta("Pegar");Quadros(2);Ok(Dica()=="Clique para arremessar","com ele na mao: "+Dica());int g0=0;r.at.Swung+=_=>g0++;InputAction.valor["Bater"]=true;Quadros(60);Ok(gr.Holding&&g0==0,"botao esquerdo ja apertado nao arremessa nem bate");InputAction.valor["Bater"]=false;Harness.Quadro();
  Cursor.lockState=CursorLockMode.None;InputAction.valor["Bater"]=true;Aperta("Bater");Quadros(3);Ok(Cursor.lockState==CursorLockMode.Locked&&gr.Holding,"depois do Esc, o primeiro clique so prende o mouse");InputAction.valor["Bater"]=false;Harness.Quadro();
  InputAction.valor["Bater"]=true;float t0=Time.time;Aperta("Bater");Ok(!gr.Holding&&g0==0,"o clique arremessa");while(g0==0&&Time.time-t0<2)Harness.Quadro();Ok(Time.time-t0 is >.3f and <.45f,$"  e o soco volta em {Time.time-t0:F2} s");InputAction.valor["Bater"]=false;
  for(int i=0;i<2;i++)Joga(r,new Vector3(4.6f,0,-9.4f),Acha("Balcao")??Acha("Sofa"));Pega(r.pc,Leve(r.pc));Ok(gr.Holding&&Dica()==""&&ponto.transform.localScale.x>1.5f,"depois de tres arremessos o texto some, a cor fica");
  r=Novo(511);var vidro=Acha("Porta_vidro");Joga(r,new Vector3(-10,0,-6.6f),vidro);Ok(vidro.morto&&r.at.Current==Tool.Hands,"cadeira quebra a porta de vidro, so com as maos");
  var sv=Acha("Servidor");int t=Campo<int>(sv,"toughness");Joga(r,new Vector3(-10,0,-1.4f),sv);Ok(Campo<int>(sv,"toughness")==t-6,$"servidor perde {t-Campo<int>(sv,"toughness")} de {t}");
  foreach(var (nome,de) in new[]{("Grade",new Vector3(-10,0,-5.6f)),("Porta_aco",new Vector3(10,0,-6.6f))}){var alvo=Acha(nome);int a=Campo<int>(alvo,"toughness");Joga(r,de,alvo);Harness.Quadro();Ok(!alvo.morto&&Campo<int>(alvo,"toughness")==a&&Aviso2()=="Isso só quebra com a marreta",$"{nome} aguenta: {Aviso2()}");}
  var es=Acha("Escrivaninha");foreach(var x in new[]{"Porta_madeira"})Quebra(Acha(x));ZeraMapa();int res=Campo<int>(es,"toughness");Mira(r.pc,es,Alcance(r.pc),out var pe,out _,true);Joga(r,pe,es);Console.WriteLine($"    escrivaninha: {res} -> {(es.morto?"quebrada":Campo<int>(es,"toughness"))}");
  // o ultimo, blindado
  r=Cerco(512,2,true,false);ZeraMapa();var cofre=r.g.LastVital;Pega(r.pc,Leve(r.pc));Quadros(60);t=Campo<int>(cofre,"toughness");Joga(r,new Vector3(10,0,-1.6f),cofre);Harness.Quadro();Ok(cofre.Locked&&Campo<int>(cofre,"toughness")==t&&Aviso2().StartsWith("Blindado"),"blindagem segura o arremesso: "+Aviso2());}

 // no chefe: tomba na defesa, tira vida na luta; e o desmaio com a mao cheia
 static void NoChefe(){var r=Cerco(520,2);var gr=Um<PlayerGrab>();while(!r.bh.Ready||Um<GameHud>().BossIsSpeaking)Harness.Quadro();
  bool Acerta(){var b=Leve(r.pc);if(!Pega(r.pc,b))return false;var it=NaMao(gr);int q=0,h=r.bh.HitsTaken,v=r.bh.Health;var de=Alcance(r.pc).Select(c=>new Vector3(c.Item1*P,0,c.Item2*P)).Where(c=>Plano(c-r.Ele) is >2.6f and <4&&!Physics.SphereCast(c+Vector3.up*1.65f,.3f,(r.Ele+Vector3.up*1.3f-c-Vector3.up*1.65f).normalized,out _,Plano(c-r.Ele)-1f,GameLayers.HittableMask,QueryTriggerInteraction.Ignore)).OrderBy(c=>MathF.Abs(Plano(c-r.Ele)-3)).First();Mirando(r.pc,new Vector3(de.x,0,de.z),r.Ele+Vector3.up*1.3f);Harness.Quadro();Mirando(r.pc,new Vector3(de.x,0,de.z),r.Ele+Vector3.up*1.3f);Aperta("Pegar");while(!it.morto&&q++<240)Harness.Quadro();return r.bh.HitsTaken!=h||r.bh.Health!=v||r.bh.IsStunned;}
  int ac=0,te=0;while(!r.bh.IsStunned&&te++<12){r.vida.StopAllCoroutines();if(Acerta())ac++;}Ok(r.bh.IsStunned&&ac==3,$"tres objetos derrubam o chefe na defesa ({te} arremessos)");
  Quadros(20);r.at.PickUp(Tool.Sledgehammer);Quebra(r.g.LastVital);while(!r.bh.Ready)Harness.Quadro();int vida=r.bh.Health;te=0;while(r.bh.Health==vida&&te++<8)Acerta();Ok(vida-r.bh.Health==6,$"na luta um objeto tira {vida-r.bh.Health} de vida");
  // desmaia com a mao cheia
  while(r.vida.IsDown)Harness.Quadro();Quadros(30);var c=Leve(r.pc);bool pegou=Pega(r.pc,c);int dano=r.g.Damage;while(!r.vida.IsDown)r.vida.TakeHit(25);Quadros(3);Ok(pegou&&c.morto&&!gr.Holding&&!r.at.HandsFull&&r.g.Damage==dano+c.Price,"desmaiou carregando: o objeto cai, quebra e conta");while(r.vida.IsDown)Harness.Quadro();Quadros(30);Ok(!Punhos(),"  e acorda com a marreta na mao");
  // derrota o chefe com um arremesso
  Poe(r.bh,"<Health>k__BackingField",6);while(!r.bh.Ready)Harness.Quadro();te=0;while(r.g.State!=GameState.Won&&te++<10)Acerta();Ok(r.g.State==GameState.Won,"o golpe final pode ser um arremesso");
  // o chefe nao pega o que esta na mao do jogador
  r=Cerco(521,2);gr=Um<PlayerGrab>();var meu=Leve(r.pc);Pega(r.pc,meu);var lista=Campo<Breakable[]>(r.bb,"throwables");foreach(var b in lista)if(b!=null&&!b.morto&&b!=meu)Quebra(b);bool acha=(Breakable)r.bb.GetType().GetMethod("FindThrowable",F).Invoke(r.bb,null)!=null;Ok(gr.Holding&&!acha&&lista.Length>25,$"o chefe ({lista.Length} objetos) nao pega o que ja esta com o jogador");}

 // de lugares sorteados, em direcoes sorteadas: sempre quebra logo, do lado certo da parede
 static void Direcoes(int s){ZeraMapa();Harness.Abre(530+s);Harness.Quadro();if(s>0)foreach(var x in Portas3.Append("Porta_madeira"))Quebra(Acha(x));var pc=Um<PlayerController>();var gr=Um<PlayerGrab>();pc.transform.position=new Vector3(4.6f,0,-9.4f);var dado=new System.Random(s);int n=0,ruim=0;float lento=0,longe=0;var quem=new List<string>();Vector3 fim=default;
  var pts=Alcance(pc).ToArray();var modelo=Leve(pc);string nome=modelo.name;var tipos=Todos<Breakable>().Where(b=>b.IsLight).GroupBy(b=>b.name).Select(k=>k.First()).ToArray();
  for(int i=0;i<110;i++){var (a,b)=pts[dado.Next(pts.Length)];var p=new Vector3(a*P,0,b*P);var t=tipos[i%tipos.Length];if(t.morto)continue;var copia=UnityEngine.Object.Instantiate(t.gameObject,new Vector3(0,-50,0),Quaternion.identity).GetComponent<Breakable>();copia.name=t.name;
   Olha(pc,p,Vector3.forward);Harness.Quadro();typeof(PlayerGrab).GetMethod("Take",F).Invoke(gr,new object[]{copia});float yaw=(float)dado.NextDouble()*360,pit=(float)dado.NextDouble()*110-55;pc.transform.rotation=Quaternion.Euler(0,yaw,0);Poe(pc,"pitch",pit);Quadros(12);pc.transform.position=p;copia.Broken+=x=>fim=x.transform.TransformPoint(Campo<Vector3>(x.GetComponent<ThrownItem>(),"middleOffset"));
   var olho=p+Vector3.up*1.65f;float t0=Time.time;Aperta("Pegar");var it=copia.GetComponent<ThrownItem>();var antes=it.transform.TransformPoint(Campo<Vector3>(it,"middleOffset"));int q=0;bool atravessou=Tapado(olho,antes);while(!copia.morto&&q++<360){Harness.Quadro();if(copia.morto)break;var m=it.transform.TransformPoint(Campo<Vector3>(it,"middleOffset"));if(Tapado(antes,m))atravessou=true;antes=m;}n++;
   lento=MathF.Max(lento,Time.time-t0);longe=MathF.Max(longe,Plano(fim-p));if(!copia.morto||atravessou||fim.y<-.1f||fim.y>3.2f){ruim++;quem.Add($"{t.name} de {p} yaw {yaw:F0} pitch {pit:F0} fim {fim}{(atravessou?" atravessou":"")}");}Quadros(20);}
  Ok(n>80&&ruim==0,$"{n} arremessos em qualquer direcao: {ruim} ruins, o mais demorado {lento:F1} s, o mais longe {longe:F1} m {string.Join("; ",quem.Take(4))}");}
 static void FotosArremesso(){void Foto(string n){Exporta(Aqui+"df_"+n+".json");Harness.jogando=true;}
  foreach(var (n,nome) in new[]{("cadeira","Cadeira"),("planta","Planta"),("computador","Computador"),("quadro","Quadro")}){ZeraMapa();Harness.Abre(540);Harness.Quadro();Quebra(Acha("Porta_madeira"));var pc=Um<PlayerController>();pc.transform.position=new Vector3(4.6f,0,-9.4f);Quadros(200);
   var b=Todos<Breakable>().Where(x=>x.name==nome&&Mira(pc,x,Alcance(pc),out _,out _,true)>0).First();if(n=="cadeira"){Mira(pc,b,Alcance(pc),out var p,out var d,true);Olha(pc,p,d);Quadros(3);Foto("mira");}
   if(!Pega(pc,b))throw new Exception("nao pegou "+nome);if(n!="quadro")Mirando(pc,new Vector3(1.5f,0,-6.1f),new Vector3(-3,1.5f,-6.1f));else Poe(pc,"pitch",5f);Quadros(3);Foto(n);
   if(n=="computador"){Aperta("Pegar");Quadros(9);Foto("voo");}}}
}
