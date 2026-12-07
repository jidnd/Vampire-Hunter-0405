// Offline conversion of the pinned CC0 source GLBs into Unity-friendly mesh data and PNGs.
// Usage: node convert_crypt_cc0_models.cjs <directory containing Three.js r180 decoders>
// This does not execute model content or fetch anything from the network.
const fs=require('fs'),path=require('path'),zlib=require('zlib');
const {pathToFileURL}=require('url');
const root=path.resolve(__dirname,'..');
const source=path.resolve(process.argv[3]||path.join(root,'VampireHunter_Demo_Independent/Evidence/free-assets-20261206/source-downloads'));
const output=path.resolve(process.argv[4]||path.join(root,'VampireHunter_Demo_Independent/Assets/Crypt/Art/ThirdParty/TevyCC0'));
const decoderDir=path.resolve(process.argv[2]);
const slugs=process.argv[5]?process.argv[5].split(','):['vault-pillar','dungeon-stone-pillar','crypt-altar-with-candles','weathered-round-top-gravestone','weathered-pointed-top-gravestone','weathered-stone-cross-gravestone'];
function png(width,height,rgba){
 const table=Array.from({length:256},(_,n)=>{for(let i=0;i<8;i++)n=(n&1)?0xedb88320^(n>>>1):n>>>1;return n>>>0;});
 const chunk=(type,data)=>{const bytes=Buffer.concat([Buffer.from(type),data]);let crc=0xffffffff;for(const b of bytes)crc=table[(crc^b)&255]^(crc>>>8);const head=Buffer.alloc(4),tail=Buffer.alloc(4);head.writeUInt32BE(data.length);tail.writeUInt32BE((crc^0xffffffff)>>>0);return Buffer.concat([head,bytes,tail]);};
 const ihdr=Buffer.alloc(13);ihdr.writeUInt32BE(width);ihdr.writeUInt32BE(height,4);ihdr[8]=8;ihdr[9]=6;
 const rows=Buffer.alloc((width*4+1)*height);for(let y=0;y<height;y++)Buffer.from(rgba.buffer,rgba.byteOffset+y*width*4,width*4).copy(rows,y*(width*4+1)+1);
 return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',ihdr),chunk('IDAT',zlib.deflateSync(rows)),chunk('IEND',Buffer.alloc(0))]);
}
const identity=()=>[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1];
function multiply(a,b){return Array.from({length:16},(_,i)=>{let s=0;const r=i%4,c=Math.floor(i/4);for(let k=0;k<4;k++)s+=a[k*4+r]*b[c*4+k];return s;});}
function local(n){
 if(n.matrix)return n.matrix;
 const [x,y,z,w]=n.rotation||[0,0,0,1],s=n.scale||[1,1,1],t=n.translation||[0,0,0];
 return [(1-2*y*y-2*z*z)*s[0],(2*x*y+2*z*w)*s[0],(2*x*z-2*y*w)*s[0],0,(2*x*y-2*z*w)*s[1],(1-2*x*x-2*z*z)*s[1],(2*y*z+2*x*w)*s[1],0,(2*x*z+2*y*w)*s[2],(2*y*z-2*x*w)*s[2],(1-2*x*x-2*y*y)*s[2],0,...t,1];
}
function vector(m,v,normal=false){
 const p=[m[0]*v[0]+m[4]*v[1]+m[8]*v[2]+(normal?0:m[12]),m[1]*v[0]+m[5]*v[1]+m[9]*v[2]+(normal?0:m[13]),m[2]*v[0]+m[6]*v[1]+m[10]*v[2]+(normal?0:m[14])];
 if(normal){const d=Math.hypot(...p)||1;for(let i=0;i<3;i++)p[i]/=d;}p[2]*=-1;return p;
}
(async()=>{
 const {MeshoptDecoder}=await import(pathToFileURL(path.join(decoderDir,'meshopt_decoder.mjs')).href);await MeshoptDecoder.ready;
 const Basis=await require(path.join(decoderDir,'basis_transcoder.js'))({wasmBinary:fs.readFileSync(path.join(decoderDir,'basis_transcoder.wasm'))});Basis.initializeBasis();
 for(const slug of slugs){
  const info=JSON.parse(fs.readFileSync(path.join(source,slug,'source.json'),'utf8'));
  const bytes=fs.readFileSync(path.join(source,slug,'source.glb'));if(bytes.toString('ascii',0,4)!=='glTF')throw Error('Not GLB');
  const len=bytes.readUInt32LE(12),gltf=JSON.parse(bytes.toString('utf8',20,20+len)),bin=bytes.subarray(28+len);
  const dir=path.join(output,slug);fs.mkdirSync(dir,{recursive:true});
  const views=gltf.bufferViews.map(v=>{
   const ext=v.extensions?.EXT_meshopt_compression;
   if(!ext)return bin.subarray(v.byteOffset||0,(v.byteOffset||0)+v.byteLength);
   const decoded=new Uint8Array(ext.count*ext.byteStride);MeshoptDecoder.decodeGltfBuffer(decoded,ext.count,ext.byteStride,bin.subarray(ext.byteOffset,ext.byteOffset+ext.byteLength),ext.mode,ext.filter||'NONE');return Buffer.from(decoded);
  });
  const access=index=>{
   const a=gltf.accessors[index],v=gltf.bufferViews[a.bufferView],data=views[a.bufferView],components={SCALAR:1,VEC2:2,VEC3:3,VEC4:4}[a.type];
   const types={5120:['readInt8',1,127],5121:['readUInt8',1,255],5122:['readInt16LE',2,32767],5123:['readUInt16LE',2,65535],5125:['readUInt32LE',4,4294967295],5126:['readFloatLE',4,1]};
   const [method,size,denom]=types[a.componentType],stride=v.byteStride||components*size,result=[];
   for(let i=0;i<a.count;i++){const values=[];for(let c=0;c<components;c++){let x=data[method]((a.byteOffset||0)+i*stride+c*size);if(a.normalized)x=Math.max(-1,x/denom);values.push(x);}result.push(values);}return result;
  };
  const images=(gltf.images||[]).map((im,i)=>{
   const raw=views[im.bufferView];let name='texture_'+i;
   if(im.mimeType==='image/ktx2'){
    const file=new Basis.KTX2File(new Uint8Array(raw));if(!file.isValid()||!file.startTranscoding())throw Error('Cannot transcode '+slug);
    const width=file.getWidth(),height=file.getHeight(),pixels=new Uint8Array(file.getImageTranscodedSizeInBytes(0,0,0,13));
    if(!file.transcodeImage(pixels,0,0,0,13,0,-1,-1))throw Error('KTX2 RGBA conversion failed');name+='.png';fs.writeFileSync(path.join(dir,name),png(width,height,pixels));file.close();file.delete();
   }else{name+=im.mimeType==='image/jpeg'?'.jpg':'.png';fs.writeFileSync(path.join(dir,name),raw);}return name;
  });
  const texture=ref=>{if(!ref)return '';const t=gltf.textures[ref.index];return images[t.extensions?.KHR_texture_basisu?.source??t.source];};
  const materials=gltf.materials.map(m=>{const p=m.pbrMetallicRoughness||{};return {name:m.name||'material',albedo:texture(p.baseColorTexture),normal:texture(m.normalTexture),metalrough:texture(p.metallicRoughnessTexture),occlusion:texture(m.occlusionTexture),emission:texture(m.emissiveTexture),color:p.baseColorFactor||[1,1,1,1],emissionColor:m.emissiveFactor||[0,0,0],roughness:p.roughnessFactor??1,metallic:p.metallicFactor??1,doubleSided:!!m.doubleSided};});
  const parts=[];
  function visit(id,parent){
   const node=gltf.nodes[id],world=multiply(parent,local(node));
   if(node.mesh!==undefined&&(!info.nodePrefix||(node.name||'').startsWith(info.nodePrefix)))for(const [i,primitive] of gltf.meshes[node.mesh].primitives.entries()){
    if((primitive.mode??4)!==4)throw Error('Expected triangle mesh');
    const a=primitive.attributes,pos=access(a.POSITION),norm=a.NORMAL!==undefined?access(a.NORMAL):[],uv=a.TEXCOORD_0!==undefined?access(a.TEXCOORD_0):pos.map(()=>[0,0]),colors=a.COLOR_0!==undefined?access(a.COLOR_0):pos.map(()=>[1,1,1,1]);
    const triangles=primitive.indices!==undefined?access(primitive.indices).flat():Array.from({length:pos.length},(_,i)=>i);
    for(let t=0;t<triangles.length;t+=3)[triangles[t+1],triangles[t+2]]=[triangles[t+2],triangles[t+1]];
    parts.push({name:(node.name||slug)+'_'+i,material:primitive.material??0,vertices:pos.flatMap(v=>vector(world,v)),normals:norm.flatMap(v=>vector(world,v,true)),uv:uv.flatMap(v=>[v[0],1-v[1]]),colors:colors.flatMap(v=>[v[0],v[1],v[2],v[3]??1]),triangles});
   }
   for(const child of node.children||[])visit(child,world);
  }
  const scene=gltf.scenes[gltf.scene||0];for(const node of scene.nodes)visit(node,identity());
  const result={slug,materials,parts};fs.writeFileSync(path.join(dir,'model.json'),JSON.stringify(result));
  fs.writeFileSync(path.join(dir,'SOURCE.txt'),`${info.name}\n${info.sourceUrl||'https://tevy.dev/models/'+slug}\nLicense: CC0-1.0\nOriginal SHA-256: ${info.files[0].sha256}\nSubset: ${info.nodePrefix||'all nodes'}\nConverted offline from archived GLB; no external code or runtime downloads.\n`);
  console.log(slug,parts.length,'parts',parts.reduce((s,p)=>s+p.triangles.length/3,0),'triangles');
 }
})().catch(error=>{console.error(error);process.exitCode=1;});
