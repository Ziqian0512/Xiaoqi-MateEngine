const fs=require('fs'),path=require('path'),crypto=require('crypto');
const project=path.resolve(__dirname,'../../../..');
const generated=process.argv[2];if(!generated)throw Error('Pass the generated image directory');
const source='Assets/Xiaoqi/Editor/SweetNotebook/Source/assets/';
const maps={
 'exec-77d0af0e-a83c-4434-8bd0-e42085a4d6fc.png':[source+'inori-frame.png'],
 'exec-14d3a18f-2853-4b6b-aebe-ee7b238f8ee2.png':[source+'journal-writing.png'],
 'exec-d373e3b1-a2d5-4349-a5c2-7963e34561c1.png':[source+'memory-album.png','Assets/Xiaoqi/Resources/SweetNotebook/memory-album.png'],
 'exec-b4369632-0c41-4565-b895-696664b7bc24.png':[source+'chibi-ivory.png',source+'chibi.png','Assets/Xiaoqi/Resources/SweetNotebook/chibi-ivory.png'],
 'exec-a5ca9df1-32b6-4a0a-a48c-208cf3a07761.png':[source+'chibi-wink.png','Assets/Xiaoqi/Resources/SweetNotebook/chibi-wink.png'],
 'exec-8e860d65-b48a-4e45-b20c-b6b5834d9ca2.png':[source+'chibi-heart.png','Assets/Xiaoqi/Resources/SweetNotebook/chibi-heart.png'],
 'exec-5adf677f-50d5-42d2-8e75-42d309ea9aed.png':['Assets/Xiaoqi/Resources/CloseCompanion/chibi-sit.png'],
 'exec-899cdab2-9e8a-4d4b-8bb4-be390bc8ec17.png':[source+'inori-coffee.png','Assets/Xiaoqi/Resources/XqMusicCover.png']
};
const manifest=[];for(const [file,targets]of Object.entries(maps)){const bytes=fs.readFileSync(path.join(generated,file));for(const target of targets){fs.copyFileSync(path.join(generated,file),path.join(project,target));manifest.push({asset:target,sha256:crypto.createHash('sha256').update(bytes).digest('hex'),generatedFile:file,width:bytes.readUInt32BE(16),height:bytes.readUInt32BE(20)});}}
fs.writeFileSync(path.join(__dirname,'assets.json'),JSON.stringify({method:'built-in image_gen; transparent alpha retained',assets:manifest},null,2)+'\n');console.log('Imported '+Object.keys(maps).length+' approved-identity illustrations, '+manifest.length+' consuming paths');
