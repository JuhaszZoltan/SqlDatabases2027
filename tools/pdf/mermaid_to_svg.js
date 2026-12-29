// A Markdown mermaid-blokkjait beágyazott SVG-re cseréli, hogy a PDF-ben ábra legyen belőlük.
// használat: node mermaid_to_svg.js <be.md> <ki.md>
// Kell hozzá a mermaid 11: npm install mermaid@11 (vagy a MERMAID_JS változóban a mermaid.min.js útvonala).
const { chromium } = require('playwright');
const fs = require('fs');
const [,, input, output] = process.argv;
const library = process.env.MERMAID_JS || require('path').join(require('path').dirname(require.resolve('mermaid')), 'mermaid.min.js');
const SCALE = 0.74;   // a mermaid 16 képpontos betűje így a szövegével nagyjából azonos méretű
(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 1000, height: 800 } });
  await page.setContent('<body></body>');
  await page.addScriptTag({ path: library });
  await page.evaluate(() => mermaid.initialize({
    startOnLoad: false, theme: 'base', fontFamily: "'Inter Display', Inter, 'Segoe UI', Arial, sans-serif",
    themeVariables: { primaryColor: '#e6f0f4', primaryBorderColor: '#14506b', primaryTextColor: '#1b2330', lineColor: '#5d6878',
      secondaryColor: '#f3f5f8', tertiaryColor: '#f8fafb', tertiaryBorderColor: '#b9c4cf', clusterBkg: '#f8fafb', clusterBorder: '#b9c4cf',
      attributeBackgroundColorOdd: '#ffffff', attributeBackgroundColorEven: '#f3f5f8', noteBkgColor: '#fbf3df', noteBorderColor: '#b98a2e' },
  }));
  const text = fs.readFileSync(input, 'utf8');
  const blocks = [...text.matchAll(/(^````[\s\S]*?^````$)|^```mermaid\n([\s\S]*?)^```$/gm)].filter(m => m[2]);
  let result = '', at = 0, n = 0;
  for (const m of blocks) {
    const { svg } = await page.evaluate(([code, id]) => mermaid.render(id, code), [m[2], 'diagram' + (++n)]);
    const natural = parseFloat(svg.match(/max-width:\s*([\d.]+)px/)[1]);
    const sized = svg.replace(/style="max-width:[^"]*"/, `style="width:${Math.round(natural * SCALE)}px"`).replace(/\n/g, ' ');
    result += text.slice(at, m.index) + '```{=html}\n<figure class="mermaid-figure">' + sized + '</figure>\n```';
    at = m.index + m[0].length;
    if (natural * SCALE > 720) console.error(`széles ábra (${Math.round(natural * SCALE)}px): ${m[2].split('\n').slice(0, 2).join(' | ')}`);
  }
  fs.writeFileSync(output, result + text.slice(at));
  console.error(n + ' diagram');
  await browser.close();
})();
