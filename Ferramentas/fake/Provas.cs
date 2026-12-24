// Testes das provas: cair do movel, pegar, ler na pasta, os dois finais e lugares sorteados.
using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using UnityEngine.UI;using UnityEngine.InputSystem;using UnityEngine.AI;
static partial class Teste{
 static EvidenceCase Pasta()=>Um<EvidenceCase>();
 static Breakable Esconde(Evidence e)=>Campo<Breakable>(e,"hidingPlace");
 static string Conta()=>Campo<Text>(Um<EvidenceHud>(),"counterText").text;
 static GameObject PastaAberta()=>Campo<GameObject>(Um<EvidenceHud>(),"folder");
 static EvidencePage Nova()=>Campo<EvidencePage>(Um<EvidenceHud>(),"newPage");
 static GameObject Jornal()=>Campo<GameObject>(Um<VictoryScreen>(),"newspaper");
 static void Encosta(PlayerController pc,Evidence e){var p=e.transform.position;pc.transform.position=new Vector3(p.x,0,p.z);Quadros(3);}
 static void Acha(PlayerController pc,int i){var e=Pasta()[i];if(!e.Dropped){pc.transform.position=new Vector3(0,0,-6.1f);Quebra(Esconde(e));Quadros(2);}if(!e.Collected)Encosta(pc,e);}
 static string Folha(EvidencePage p,string c)=>Campo<Text>(p,c).text;

 static void ProvasT(string p){switch(p){case "pasta":LePasta();break;case "finais":DoisFinais();break;case "sorteio0":case "sorteio1":SorteiaProvas(p[7]-'0');break;case "partida":PartidaProvas();break;}}

 static void LePasta(){ZeraMapa();Harness.Abre(800);Harness.Quadro();var pc=Um<PlayerController>();var k=Pasta();var hud=Um<EvidenceHud>();var pags=Campo<EvidencePage[]>(hud,"pages");Quadros(3);
  Ok(k.Total==6&&k.Found==0&&Conta()=="Provas (Tab): 0 de 6"&&!PastaAberta().activeSelf&&!Nova().gameObject.activeSelf,"comeca sem provas: "+Conta());
  int soma=0;for(int i=0;i<6;i++){var e=k[i];int v=int.Parse(e.Amount.Replace("R$ ","").Replace(".",""));if(i>0)soma+=v;else soma-=v;Ok(!e.gameObject.activeSelf&&Esconde(e)!=null&&e.Text.Length>30&&e.Hint.Length>5&&Campo<Breakable[]>(e,"hidingPlaces").All(b=>b!=null),$"{e.Title}: {Campo<Breakable[]>(e,"hidingPlaces").Length} lugares, agora em {Esconde(e).name}");}
  Ok(soma==0,"as cinco notas somam a verba do reajuste");Ok(Todos<Breakable>().Count(b=>b.name=="Quadro")==6,"os seis quadros da nota existem no andar");
  InputAction.valor["Pasta"]=true;Quadros(2);Ok(PastaAberta().activeSelf&&pags.Length==6&&pags.Select((p,i)=>!Campo<GameObject>(p,"paper").activeSelf&&Campo<GameObject>(p,"blank").activeSelf&&Folha(p,"hintText")==k[i].Hint).All(x=>x),"Tab abre a pasta com seis dicas");
  var z=pc.transform.position;InputAction.valor["Andar"]=new Vector2(0,1);Quadros(20);InputAction.valor["Andar"]=Vector2.zero;Ok(Plano(pc.transform.position-z)>.5f,"da para andar com a pasta aberta");InputAction.valor["Pasta"]=false;Quadros(2);Ok(!PastaAberta().activeSelf,"soltar o Tab fecha");
  // um movel que nao esconde nada
  var fora=Todos<Breakable>().First(b=>b.name=="Lixeira");Quebra(fora);Quadros(2);Ok(Enumerable.Range(0,6).All(i=>!k[i].Dropped),"lixeira nao solta prova");
  var ic=Campo<RawImage[]>(Um<Minimap>(),"evidenceIcons");Ok(ic.Length==6&&ic.All(x=>!x.gameObject.activeSelf),"nenhum envelope no mapa");
  for(int i=0;i<6;i++){if(i==5){Um<PlayerAttack>().PickUp(Tool.Sledgehammer);}var e=k[i];var b=Esconde(e);var pb=b.transform.position;pc.transform.position=new Vector3(0,0,-6.1f);Quadros(200);Quebra(b);Quadros(2);
   bool caiu=e.OnTheFloor&&e.gameObject.activeSelf&&Plano(e.transform.position-pb)<.46f&&e.transform.position.y==1.3f&&ic[i].gameObject.activeSelf&&ic.Count(x=>x.gameObject.activeSelf)==1&&k.Found==i;string av=Aviso2();
   InputAction.valor["Pasta"]=true;Quadros(2);string dica=Folha(pags[i],"hintText");InputAction.valor["Pasta"]=false;Quadros(1);Encosta(pc,e);
   Ok(caiu&&dica.StartsWith("O envelope já caiu")&&k.Found==i+1&&e.Collected&&!e.gameObject.activeSelf&&!ic[i].gameObject.activeSelf&&Conta()==$"Provas (Tab): {i+1} de 6"&&Nova().gameObject.activeSelf&&Folha(Nova(),"titleText")==e.Title&&Folha(Nova(),"bodyText")==e.Text,$"{e.Title}: cai, aparece no mapa e vai para a pasta. \"{av}\" / \"{Aviso2()}\"");
   if(i==0)Ok(Aviso2()=="É uma prova contra o chefe! Segure Tab para abrir a pasta","a primeira ensina o Tab");
   if(i==2){Ok(Um<GameHud>().BossIsSpeaking&&Texto("speakerText")=="CHEFE, NO ALTO-FALANTE","na terceira, o chefe reclama: "+Texto("speakerText"));Ok(Campo<AudioSource>(Um<BossVoice>(),"mouth").clip.name=="chefe_papeis","com a voz certa");}
   if(i==3){Quadros(60*10);Ok(!Nova().gameObject.activeSelf,"o papel some sozinho");}}
  Ok(k.IsComplete&&AudioSource.tocou.GetValueOrDefault("pasta_completa")==1&&AudioSource.tocou.GetValueOrDefault("prova")==6&&AudioSource.tocou.GetValueOrDefault("pasta")>=7&&Campo<AudioClip>(Um<BossVoice>(),"suspicion").name=="chefe_papeis","pasta completa: "+Aviso2());
  InputAction.valor["Pasta"]=true;Quadros(2);Ok(!Nova().gameObject.activeSelf&&pags.All(p=>Campo<GameObject>(p,"paper").activeSelf&&!Campo<GameObject>(p,"blank").activeSelf),"a pasta mostra as seis");InputAction.valor["Pasta"]=false;
  // arremessar um quadro que esconde a prova: cai onde quebrou
  {ZeraMapa();Harness.Abre(801);Harness.Quadro();pc=Um<PlayerController>();var e=Pasta()[3];var q=Esconde(e);Mira(pc,q,Alcance(pc),out var p,out var d,true);Olha(pc,p,d);Harness.Quadro();var m=Um<PlayerGrab>();Aperta("Pegar");Quadros(20);bool pegou=m.Holding;Ok(pegou&&!e.Dropped,"pega o quadro com a prova dentro");pc.transform.position=new Vector3(-6,0,-6.1f);Mirando(pc,pc.transform.position,new Vector3(3,1.5f,-6.1f));Harness.Quadro();Aperta("Bater");Quadros(90);
   Ok(e.OnTheFloor&&Livre(pc,e),$"arremessado, a prova cai onde ele quebrou: {e.transform.position}");}
  // recomecar esvazia a pasta
  {ZeraMapa();Harness.Abre(802);Harness.Quadro();Ok(Pasta().Found==0&&Conta().EndsWith("0 de 6"),"partida nova, pasta vazia");}}

 // algum ponto que o jogador alcanca fica dentro da area do envelope
 static bool Livre(PlayerController pc,Evidence e){var p=e.transform.position;return Alcance(pc).Any(c=>MathF.Abs(c.Item1*P-p.x)<.6f&&MathF.Abs(c.Item2*P-p.z)<.6f);}

 static void DoisFinais(){Robo Vence(int s,int quantas){var r=Pessoal(s,2);for(int i=0;i<quantas;i++)Acha(r.pc,i);r.pc.transform.position=new Vector3(0,0,-6.1f);Derrota(r.bh);return r;}
  {var r=Vence(810,3);Quadros(60*4);Ok(r.g.State==GameState.Won&&Papel().activeSelf&&!Jornal().activeSelf&&Campo<Text>(Um<VictoryScreen>(),"evidenceText").text=="Provas: 3 de 6","com 3 provas: o aumento aprovado de sempre");
   for(int i=3;i<6;i++)Acha(r.pc,i);Ok(!Papel().activeSelf&&Aviso2().StartsWith("Pasta completa: a história"),"achar o resto depois da vitoria troca o final: "+Aviso2());Quadros(60*4);Ok(Jornal().activeSelf&&!Papel().activeSelf&&Campo<RawImage>(Um<VictoryScreen>(),"newspaperStamp").color.a==1,"e o jornal sai com o carimbo");Quadros(60*15);Ok(!Jornal().activeSelf,"depois some, para continuar quebrando");}
  {var r=Vence(811,6);Quadros(100);bool cedo=Jornal().activeSelf;Quadros(140);var v=Um<VictoryScreen>();Ok(!cedo&&Jornal().activeSelf&&!Papel().activeSelf&&Campo<RawImage>(v,"newspaperStamp").gameObject.activeSelf&&!Nova().gameObject.activeSelf&&Campo<Text>(v,"newspaperDamageText").text.Contains("R$ "),"com as seis, o final e o jornal: "+Campo<Text>(v,"newspaperDamageText").text);}
  // o jogador ainda esta com o primeiro papel na tela quando acha a ultima
  {var r=Vence(812,5);for(int i=0;i<60*8&&!Papel().activeSelf;i++)Harness.Quadro();Quadros(20);Acha(r.pc,5);Quadros(5);Ok(!Papel().activeSelf,"a ultima no meio do carimbo tira o primeiro papel");int j=0;for(int i=0;i<60*22;i++){Harness.Quadro();if(Jornal().activeSelf)j++;if(Papel().activeSelf)j=-9999;}Ok(j>60*13&&!Jornal().activeSelf,$"e so o jornal aparece, por {j/60f:F0} s");}
  // no meio da luta e com o chefe na sala
  {var r=Pessoal(813,2);var e=Pasta()[5];Ok(e.OnTheFloor,"o caderno cai do cofre no comeco da luta");Encosta(r.pc,e);Ok(e.Collected&&r.g.State==GameState.Fighting,"e da para pegar lutando");for(int i=0;i<2;i++)Acha(r.pc,i);Ok(Texto("speakerText")=="CHEFE","com ele na empresa, a fala nao vem do alto-falante: "+Texto("speakerText"));}}

 static void SorteiaProvas(int k){for(int i=0;i<k*997;i++)UnityEngine.Random.Range(0,9);int mal=0,n=0;var onde=new Dictionary<string,int>();for(int s=0;s<30;s++){ZeraMapa();Harness.Abre(8200+k*100+s);Harness.Quadro();var pc=Um<PlayerController>();Um<LockedDoor>().Unlock();foreach(var p in Portas3.Append("Porta_madeira"))Quebra(Acha(p));{var q=Um<LockedDoor>().transform.position;pc.transform.position=new Vector3(q.x,0,q.z+.7f);Quadros(60);}
   for(int i=0;i<6;i++){var e=Pasta()[i];if(e.Dropped)continue;var b=Esconde(e);string nm=b.transform.parent.name+"/"+b.name;onde[nm]=onde.GetValueOrDefault(nm)+1;pc.transform.position=new Vector3(0,0,-6.1f);ZeraMapa();if(Mira(pc,b,Alcance(pc),out var p,out var d,true)>0)pc.transform.position=p;else{mal++;Console.WriteLine($"    sem lugar para bater em {nm}");}
    b.Locked=false;for(int j=0;j<99&&!b.IsBroken;j++)b.TakeHit(Tool.Sledgehammer,4,b.transform.position+Vector3.up,d);bool caiu=e.Dropped;Harness.Quadro();ZeraMapa();n++;if(!caiu||!(e.Collected||Livre(pc,e))){mal++;Console.WriteLine($"    fora do alcance: {nm}, envelope em {e.transform.position}");}}}
  Ok(mal==0&&n==180,$"{n} provas em 30 partidas: todas caem e dao para pegar; {onde.Count} lugares usados");}

 // partida inteira: arrebenta tudo andando, acha as seis e vence
 static void PartidaProvas(){ZeraMapa();var r=Cerco(850,2,true,false);r.at.PickUp(Tool.Sledgehammer);for(int i=0;i<5;i++)Acha(r.pc,i);r.pc.transform.position=new Vector3(4.6f,0,-9.4f);int q=0;while(!r.bb.OnGuard&&q++<60*60)Harness.Quadro();for(int i=0;i<3;i++)r.bh.TakeHit(4);Quadros(50);Quebra(r.g.LastVital);Quadros(3);Ok(r.g.State==GameState.Fighting&&Pasta().Found==5,"cinco provas e a luta comeca");Acha(r.pc,5);
  float t0=Time.time;q=0;while(!r.bh.Ready&&q++<900)Harness.Quadro();q=0;while(r.g.State==GameState.Fighting&&q++<60*150){float d=Plano(r.Ele-r.Eu);bool foge=r.an.estado=="Socar"&&r.an.tempo is >.05f and <.45f;var de=r.Eu-r.Ele;de.y=0;r.Passo(r.bh.Ready?(foge?r.Eu+de.normalized:d>1.7f?r.Ele:null):null,r.Ele+Vector3.up*1.2f,d<2&&r.bh.Ready);}
  Ok(r.g.State==GameState.Won,$"vence de marreta em {Time.time-t0:F0} s");Quadros(60*4);Ok(Jornal().activeSelf,"e termina no jornal");}

 static void FotosProvas(){void Foto(string n){Exporta(Aqui+"df_"+n+".json");Harness.jogando=true;}
  ZeraMapa();Harness.Abre(860);Harness.Quadro();var pc=Um<PlayerController>();Quadros(500);var e=Pasta()[0];var b=Esconde(e);pc.transform.position=new Vector3(0,0,-3);Quebra(b);Quadros(30);var p=e.transform.position;Mirando(pc,new Vector3(p.x-1.2f,0,p.z-1.3f),p);Quadros(6);Foto("envelope");Encosta(pc,e);Mirando(pc,new Vector3(-1,0,-3.4f),new Vector3(2,1.3f,3));Quadros(20);Foto("achou");
  Acha(pc,1);Acha(pc,3);Quebra(Esconde(Pasta()[2]));Mirando(pc,new Vector3(0,0,-9),new Vector3(0,1.3f,-5));InputAction.valor["Pasta"]=true;Quadros(4);Foto("pasta");Acha(pc,2);Acha(pc,4);Acha(pc,5);InputAction.valor["Pasta"]=true;Quadros(4);Foto("completa");InputAction.valor["Pasta"]=false;
  {var r=Pessoal(861,2);for(int i=0;i<3;i++)Acha(r.pc,i);Mirando(r.pc,r.Ele+new Vector3(-1.5f,0,-2.5f),r.Ele+Vector3.up*.6f);Derrota(r.bh);Quadros(240);Foto("aumento");for(int i=3;i<6;i++)Acha(r.pc,i);Mirando(r.pc,r.Ele+new Vector3(-1.5f,0,-2.5f),r.Ele+Vector3.up*.6f);Quadros(260);Foto("jornal");}}
}
