// Reuse the exact existing canvas/grid/wash/rail/header; omit page artwork.
const path = require('path');
const {chromium} = require(process.env.XQ_NODE_MODULES ? path.join(process.env.XQ_NODE_MODULES, 'playwright') : 'playwright');
(async () => {
  const browser = await chromium.launch({channel: 'msedge', headless: true});
  const page = await browser.newPage({viewport: {width: 1920, height: 1080}, deviceScaleFactor: 2});
  await page.goto('file:///' + path.join(__dirname, 'Source/preview.html').replace(/\\/g, '/'));
  await page.evaluate(() => { show('preferences'); document.querySelector('.gear').classList.add('active'); });
  await page.addStyleTag({content: 'body{background:transparent!important}.canvas{box-shadow:none!important}.footer{visibility:hidden!important}'});
  await page.locator('.canvas').screenshot({path: path.join(__dirname, '../../Resources/SweetNotebook/preferences-surface.png'), omitBackground: true});
  await browser.close();
  console.log('Exported the existing workbench shell for preferences: 2880x1620');
})().catch(error => { console.error(error); process.exitCode = 1; });
