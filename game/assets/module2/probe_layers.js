const s = app.activeSprite;
if (!s) throw new Error('Önce bir ASE veya PNG dosyası açın.');
console.log('layers=' + s.layerCount);
for (let i = 0; i < s.layerCount; i++) {
  const layer = s.layer(i);
  console.log(i + ':' + layer.name + ':cel=' + (layer.cel(0) ? 'yes' : 'no'));
}
