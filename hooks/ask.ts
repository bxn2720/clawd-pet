// Clawd with his arm up, for the question dialog: that site takes no placed
// Boxes, so here he is an SVG that moves by its own CSS.

const B = '#D97757'
const box = (x: number, y: number, w: number, h: number, fill: string, cls = '') =>
  `<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${fill}"${cls && ` class="${cls}"`}/>`

export const ASKING = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 14 17" width="84" height="102" shape-rendering="crispEdges">
<style>
.hop{animation:hop 2.6s infinite;transform-origin:7px 16px}
@keyframes hop{0%,34%,100%{transform:none}4%{transform:scale(1.1,.86)}10%{transform:translateY(-2px)}16%{transform:scale(1.1,.86)}22%{transform:translateY(-2px)}28%{transform:scale(1.08,.9)}}
.a{animation:a .5s steps(1) infinite}.b{animation:b .5s steps(1) infinite}
@keyframes a{0%{opacity:1}50%{opacity:0}}@keyframes b{0%{opacity:0}50%{opacity:1}}
.eye{animation:eye 3.7s steps(1) infinite;transform-box:fill-box;transform-origin:50% 80%}
@keyframes eye{0%{transform:none}95%{transform:scaleY(.3)}}
.q{animation:q 1.3s ease-in-out infinite}
@keyframes q{50%{transform:translateY(-.7px)}}
@media (prefers-reduced-motion:reduce){.hop,.eye,.q,.a,.b{animation:none}.b{opacity:0}}
</style>
<g class="q">${box(6, 1, 3, 1, '#F2C14E')}${box(8, 2, 1, 1, '#F2C14E')}${box(7, 3, 1, 1, '#F2C14E')}${box(7, 5, 1, 1, '#F2C14E')}</g>
<g class="hop">
${box(3, 8, 8, 6, B)}${[3, 5, 8, 10].map(x => box(x, 14, 1, 2, B)).join('')}
${box(1, 10, 2, 2, B)}
<g class="a">${box(11, 7, 2, 2, B)}${box(11, 9, 1, 1, B)}</g>
<g class="b">${box(11, 6, 2, 2, B)}${box(11, 8, 1, 1, B)}</g>
${box(4, 9, 1, 1, '#17130F', 'eye')}${box(9, 9, 1, 1, '#17130F', 'eye')}
</g></svg>`
