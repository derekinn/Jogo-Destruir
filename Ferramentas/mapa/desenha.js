// Gera as imagens do mapa. Medidas em metros, iguais às do montador (GameAssembler.BuildWalls).
// node desenha.js pasta_de_saida
const {chromium}=require('playwright'),fs=require('fs');
const saida=process.argv[2]||__dirname+'/../../Assets/Jogo/Imagens';
const cor=JSON.parse(process.env.CORES||'{}');
const C={piso:'#34414B',corredor:'#465561',vital:'#7E6220',parede:'#FFFAF0',janela:'#BFE6EE',escuro:'#17191D',ouro:'#F0BE3C',creme:'#FFF6E0',vermelho:'#E0452F',aPiso:.92,aParede:1,...cor};
const S={administrativo:[-6,6,-4.5,4.5],servidor:[-14,-6.3,-4.5,4.5],cofre:[6.3,14,-4.5,4.5],corredor:[-14,14,-7.5,-4.7],gerador:[-14,-6.1,-14.5,-7.7],almoxarifado:[-5.9,-2.1,-14.5,-7.7],recepcao:[-1.9,6.9,-14.5,-7.7],copa:[7.1,14,-14.5,-7.7]};
const vit=['servidor','gerador','cofre'];
const ret=(x0,x1,z0,z1,at='')=>`<rect x="${x0}" y="${z0}" width="${(x1-x0).toFixed(3)}" height="${(z1-z0).toFixed(3)}" ${at}/>`;
const E=.3,h=E/2; // espessura das paredes no desenho
const px=(z,a,b,gs=[])=>{let o='',f=a;for(const [c,w] of gs){o+=ret(f,c-w/2,z-h,z+h);f=c+w/2;}return o+ret(f,b,z-h,z+h);};
const pz=(x,a,b,gs=[])=>{let o='',f=a;for(const [c,w] of gs){o+=ret(x-h,x+h,f,c-w/2);f=c+w/2;}return o+ret(x-h,x+h,f,b);};
const O=-14.1,L=14.1,N=4.6,B=-14.6; // eixos das paredes de fora
const jx=(z,a,b)=>ret(a,b,z-.075,z+.075),jz=(x,a,b)=>ret(x-.075,x+.075,a,b);
function andar(){
 // o piso vai até o eixo das paredes, senão sobra fresta
 const pisos=Object.entries(S).map(([n,r])=>ret(r[0]-.15,r[1]+.15,r[2]-.12,r[3]+.12,`fill="${vit.includes(n)?C.vital:n==='corredor'?C.corredor:C.piso}"`)).join('')+ret(14,16,-7.05,-5.15,`fill="${C.corredor}"`);
 const portas=[-10,0,10].map(x=>[x,1.4]);
 const paredes=px(N,O-h,L+h,[[-3.3,3.2],[3.8,3]])+px(B,O-h,L+h,[[-.1,2.4],[2.5,1.8],[5.1,2.4]])+pz(O,B-h,N+h,[[-6.1,1.6]])+pz(L,B-h,N+h,[[-11,3.2],[-6.1,1.4]])
  +px(-4.6,O,L,portas)+px(-7.6,O,L,[[-10,1.4],[-4,1.4],[2.5,1.8],[10.5,1.8]])+pz(-6.15,-4.6,N)+pz(6.15,-4.6,N)+pz(-6,B,-7.6)+pz(-2,B,-7.6)+pz(7,B,-7.6)
  +px(-5.15,L,16+h)+px(-7.05,L,16+h)+pz(16,-7.05-h,-5.15+h);
 const janelas=jx(N,-4.9,-1.7)+jx(N,2.3,5.3)+jx(B,-1.3,1.1)+jx(B,1.6,3.4)+jx(B,3.9,6.3)+jz(O,-6.9,-5.3)+jz(L,-12.6,-9.4);
 const elevador=`<path d="M14.5 -6.8L15.7 -5.4M14.5 -5.4L15.7 -6.8" stroke="${C.parede}" stroke-width=".13" opacity=".7"/>`+ret(14.03,14.17,-6.8,-5.4,`fill="${C.parede}" opacity=".6"`);
 // única porta que não quebra: a do almoxarifado
 const porta=ret(-4.7,-3.3,-7.68,-7.52,`fill="${C.parede}" opacity=".5"`);
 const fora=`<g fill="${C.escuro}" opacity=".4">${ret(O-.38,L+.38,B-.38,N+.38)}${ret(14,16.38,-7.43,-4.77)}</g>`;
 return [1024,512,`<g transform="translate(512,256) scale(25,-25) translate(0,5)">${fora}<g opacity="${C.aPiso}">${pisos}</g>${elevador}${porta}<g fill="${C.janela}">${janelas}</g><g fill="${C.parede}" opacity="${C.aParede}">${paredes}</g></g>`];}
function cone(){ // aparece com 256 px na tela; abertura igual à da câmera (60 graus de altura em 16:9 dá 91,5 de largura)
 const R=196,a=45.75*Math.PI/180,x=R*Math.sin(a),y=-R*Math.cos(a);
 return [512,512,`<defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="0" cy="0" r="${R}"><stop offset="0" stop-color="${C.creme}" stop-opacity=".6"/><stop offset=".55" stop-color="${C.creme}" stop-opacity=".24"/><stop offset="1" stop-color="${C.creme}" stop-opacity="0"/></radialGradient></defs>
 <g transform="translate(256,256)"><path d="M0 0L${-x} ${y}A${R} ${R} 0 0 1 ${x} ${y}Z" fill="url(#g)"/></g>`];}
const seta=()=>[64,64,`<g transform="translate(32,33)"><path d="M0 -25L20 19L0 9L-20 19Z" fill="${C.creme}" stroke="${C.escuro}" stroke-width="9" stroke-linejoin="round" paint-order="stroke"/></g>`];
const icone=d=>[64,64,`<g transform="translate(32,32)"><circle r="29" fill="${C.escuro}" opacity=".85"/><circle r="26" fill="${C.ouro}"/>${d}</g>`];
const servidor=()=>icone([-14.5,-4.2,6.1].map(y=>`<rect x="-14" y="${y}" width="28" height="8.4" rx="1.8" fill="${C.escuro}"/><circle cx="9" cy="${y+4.2}" r="1.9" fill="${C.ouro}"/><rect x="-10.5" y="${y+3.2}" width="11" height="2" fill="${C.ouro}"/>`).join(''));
const gerador=()=>icone(`<path d="M4 -19L-13 4H-2L-4 19L13 -4.5H2Z" fill="${C.escuro}"/>`);
const cofre=()=>icone(`<rect x="-15" y="-14.5" width="30" height="28" rx="3.6" fill="${C.escuro}"/><rect x="-11" y="13" width="6" height="4" fill="${C.escuro}"/><rect x="5" y="13" width="6" height="4" fill="${C.escuro}"/><circle r="8.6" cy="-.5" fill="none" stroke="${C.ouro}" stroke-width="2.6"/><path d="M0 -9V8M-8.5 -.5H8.5" stroke="${C.ouro}" stroke-width="2.4"/>`);
const destruido=()=>[64,64,`<g transform="translate(32,32)" stroke-linecap="round" fill="none"><path d="M-15 -15L15 15M15 -15L-15 15" stroke="${C.escuro}" stroke-width="18"/><path d="M-15 -15L15 15M15 -15L-15 15" stroke="${C.vermelho}" stroke-width="10.5"/></g>`];
// o rosto do chefe, com o topete
const chefe=()=>[64,64,`<g transform="translate(32,32)"><circle r="29" fill="${C.escuro}" opacity=".85"/><circle r="26" fill="${C.vermelho}"/><path d="M-11 -11C-12 14 -6 19 0 19C6 19 12 14 11 -11Z" fill="#F0C39C"/><path d="M-13.5 1C-15.5 -9 -12 -15 -5 -16C1 -21.5 13 -20 13.5 -12C15 -8 14.5 -3 13.5 1C11.5 -1 11 -5 9 -7C3 -5.5 -5 -5.5 -9.5 -8C-11 -5 -11.5 -1 -13.5 1Z" fill="${C.escuro}"/><path d="M-8.5 -1.5L-2 1.2M8.5 -1.5L2 1.2" stroke="${C.escuro}" stroke-width="3" stroke-linecap="round"/><path d="M-4.5 11.5Q0 8.5 4.5 11.5" stroke="${C.escuro}" stroke-width="2.4" fill="none" stroke-linecap="round"/></g>`];
(async()=>{fs.mkdirSync(saida,{recursive:true});const b=await chromium.launch();
 for(const [n,[w,hh,d]] of Object.entries({Mapa_andar:andar(),Mapa_cone:cone(),Mapa_seta:seta(),Mapa_servidor:servidor(),Mapa_gerador:gerador(),Mapa_cofre:cofre(),Mapa_destruido:destruido(),Mapa_chefe:chefe()})){
  const p=await b.newPage({viewport:{width:w,height:hh}});await p.setContent(`<style>*{margin:0}svg{display:block}</style><svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${hh}">${d}</svg>`);await p.screenshot({path:`${saida}/${n}.png`,omitBackground:true});await p.close();}
 await b.close();})();
