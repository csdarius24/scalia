# SCIALLA — landing page (tervezet)

Egyoldalas, konverzióközpontú landing page a SCIALLA coaching márkának.
Statikus HTML + CSS + ~120 sor JavaScript. Nincs build-lépés, nincs függőség.

---

## Fájlok

```
index.html            a landing page (12 szekció)
adatvedelem.html      jogi aloldal (kitöltendő)
impresszum.html       jogi aloldal (kitöltendő)
vercel.json           biztonsági fejlécek + cache
.vercelignore         mi NEM kerül fel a deployra
.gitignore            mi NEM kerül fel a GitHubra
assets/
  styles.css          teljes design rendszer, CSS custom property tokenekkel
  script.js           scroll-reveal, sticky header, mobil menü, CTA sáv, aktív menüpont, Cal.com, űrlap, animációk
  img/favicon.svg
_ajanlat/             árajánlat — se a GitHubra, se a deployra nem kerül fel
```

---

## Helyi megtekintés

```bash
python -m http.server 4321
```

Utána: `http://localhost:4321`

---

## Kitelepítés

A repo Vercelhez van kötve, tehát elég pusholni:

```bash
git add -A && git commit -m "Landing page" && git push
```

Kézi deployhoz: `npx vercel --prod`

---

## Az oldal szerkezete

| # | Szekció | Layout |
|---|---|---|
| 01 | Hero | aszimmetrikus split, hangulatkép jobbra kifutva |
| 02 | Miben segítek | hajszálvonalas sorindex |
| 03 | Kinek szól | Nebbia sáv, sticky cím + kétszintű lista |
| 04 | Rólam | fotó nélkül: sticky cím + szöveg és szakmai háttér |
| 05 | Hogyan dolgozunk | négylépéses idővonal |
| 06 | Képsáv | teljes szélességű fotó, 21:9 |
| 07 | Szemlélet | teljes szélességű sötét sáv, egy mondat |
| 08 | Vélemények | tipográfiai idézetek, kártya nélkül |
| 09 | Mit / mit nem | kétoszlopos szedés |
| 09b | Díjak | Rapid Segítség + Fullextrás csomag, lemondási feltétel |
| 10 | Gyakori kérdések | Nebbia sáv, natív `<details>` harmonika |
| 11 | Első beszélgetés | az oldal egyetlen panelje |
| 12 | Időpontfoglalás | nagy tipográfiai blokk |

---

## Fotók — FONTOS

A demóban **Unsplash-fotók vannak beágyazva közvetlen CDN-linkkel** (nincsenek
letöltve a repóba). Az Unsplash-licenc ezt megengedi, kereskedelmi célra is,
külön feltüntetés nélkül.

| Hol | Kép |
|---|---|
| Hero (és OG-kép) | `photo-1728931710079-5fff6ae56b89` — teáscsésze, jegyzetfüzet |
| Képsáv | `photo-1703914647827-5e4d2e7d5365` — tea laptop mellett (online jelleg) |

**A coach nem szeretne megjelenni az oldalon**, ezért portré nincs; csak arc nélküli
hangulatképek. Élesítés előtt érdemes őket letölteni a repóba, mert külső CDN-ről
betölteni képet éles oldalon törékeny (ha az Unsplash változtat, a kép eltűnik).

A csere menete: tedd a fotókat az `assets/img/` mappába, és írd át az `index.html`
két `<img>` blokkját (hero, képsáv).
Javasolt méret: 1600 × 2000 px (hero) és 2400 × 1030 px (képsáv), WebP vagy AVIF.

Amíg stockfotó van bent, a `.photo` és `.band__img` osztály egységes tónust ad
nekik (`saturate(.92) contrast(1.03)` + finom sötét lefutás), hogy a paletta
része legyenek, ne vendégek benne.

---

## Amit ki kell cserélni élesítés előtt

A cserélendő helyeket az oldalon **szaggatottan aláhúzott, sárgaréz színű
`[ szögletes zárójeles ]` szöveg** jelöli — így az ügyfél is látja, mi hiányzik.

| Mi | Hol |
|---|---|
| Két hangulatkép letöltése a repóba (lásd fent) | `index.html` `<img>` blokkok |
| A coach neve (csak ha szeretné) | `index.html` — `.prose` első bekezdése |
| **Vélemények** | `index.html` — `#velemenyek`; jelenleg mintaszöveg |
| E-mail, telefon, Facebook URL | `index.html`, jogi oldalak |
| Cal.com esemény útvonala | `index.html` — `#calEmbed` `data-cal-link` attribútuma (lásd lent) |
| Adatvédelmi és impresszum szövegek | `adatvedelem.html`, `impresszum.html` |
| OG-kép URL-je | `index.html` `<head>` — most a vercel.app címre mutat, élesítéskor a saját domainre |
| `noindex` meta törlése | mindhárom HTML `<head>` |

> **A véleményeket kötelező valódira cserélni.** Kitalált ügyfélvéleményt
> közzétenni fogyasztóvédelmi jogszabályba ütközik. A szekcióban erre
> figyelmeztető szöveg is van — azt is töröld, amikor bekerülnek a valódiak.

> Az asset-hivatkozásokon `?v=9` verziószám van. **Minden CSS/JS módosítás után
> növeld meg** (`?v=10`), különben a visszatérő látogató egy órán át a régi
> fájlt kapja a Vercel cache-éből.

---

## Design rendszer dióhéjban

| Token | HEX | Szerep |
|---|---|---|
| `--carta` | `#FAF9F7` | alap háttér |
| `--nebbia` | `#EFEEEA` | másodlagos sáv és az egyetlen panel |
| `--ink` | `#1F2A28` | szöveg, gombok, sötét sáv, footer |
| `--pietra` | `#5C6461` | másodlagos szöveg |
| `--filo` | `#DFDDD7` | hajszálvonal |
| `--ottone` | `#7F6440` | akcent világos alapon |
| `--ottone-chiaro` | `#C4A574` | akcent sötét alapon |

Betűk: **Newsreader** (címek, 200–400 súly) + **Schibsted Grotesk** (szöveg, UI).
Töréspontok: 600 / 900 / 1000 / 1200 px. 1000 px alatt a fejlécben „Menü” gomb nyit egy
teljes képernyős menüt (csak JS-sel), és alsó sticky CTA sáv jelenik meg a hero elhagyása után.

---

## Ellenőrzött viselkedés

Böngészőben, futó szerveren mérve — nem csak elméletben:

- **Nincs vízszintes görgetés** 320 / 375 / 768 / 1024 / 1440 / 1920 px-en.
- **Nincs konzolhiba**, nincs 404-es kérés, mindhárom fotó betölt.
- **A tartalom JavaScript nélkül is látszik** (a rejtett kezdőállapotot csak a
  `js` osztály kapcsolja be, plusz van egy 4 másodperces biztonsági háló).
- **A GYIK JavaScript nélkül is működik** — natív `<details>` elem.
- **`prefers-reduced-motion`** esetén minden animáció kikapcsol.
- **Minden érintési cél ≥ 44 px**, átfedés nélkül.
- **Sticky elemek** (header, „Kinek szól” és GYIK cím) mérve működnek — a `html`-en
  `overflow-x: clip` van, nem `hidden` a `body`-n, épp emiatt.
- **Aktív menüpont** követi a görgetést, szekciónként pontosan egy aktív.
- Egy `h1`, hézagmentes címhierarchia, minden képnek van `alt`-ja,
  minden horgonylink létező célra mutat.
- Képek `aspect-ratio`-val és `srcset`-tel, előre lefoglalt hellyel (nincs
  layout-ugrás).

> A `.claude/launch.json` csak helyi előnézethez kell; se a GitHubra, se a
> deployra nem kerül fel.

---

## Időpontfoglalás (Cal.com)

A `#foglalas` szekcióban beágyazott Cal.com naptár van, de **csak akkor jelenik meg,
ha az `index.html`-ben a `#calEmbed` elem `data-cal-link` attribútuma ki van töltve**
(pl. `data-cal-link="scialla/ismerkedes"`, vagyis a `cal.com/` utáni rész).

- Üres értéknél nincs naptár; ilyenkor a kapcsolatfelvételi űrlap a foglalás módja.
- A Cal.com szkript csak akkor töltődik be, amikor a látogató a foglalás közelébe görget.
- Ha a szkript nem tölt be, vagy 12 másodperc alatt nem jelenik meg a naptár, az űrlap marad
- Élő naptár mellett az űrlap „Inkább írnál?” címmel, másodlagos útként jelenik meg.
- **Az adatvédelmi tájékoztatóba be kell írni a Cal.com-ot** mint adatfeldolgozót.

Helyi előnézet Python nélkül: `powershell -File .claude/serve.ps1` → `http://localhost:4321`

---

## Kapcsolatfelvételi űrlap

A `#foglalas` szekció alján (`#uzenet`). Mezők: név*, e-mail*, telefon, témák
(több is jelölhető), szolgáltatás (ismerkedő / Rapid Segítség), időpont-preferencia (délelőtt / délután / este), szabad szöveg,
adatkezelési hozzájárulás*. Magyar nyelvű, mezőnkénti hibaüzenetek; spamcsapda (`_gotcha`).

**Küldés:** a `#contactForm` `action` attribútuma dönt.

- `mailto:hello@scialla.hu` (jelenleg): a látogató levelezőprogramja nyílik meg a kitöltött levéllel.
- `https://formspree.io/f/…` (ajánlott élesben): háttérben küld, utána köszönő üzenet jelenik meg.
  Ingyenes Formspree fiók → új űrlap → az URL-t az `action`-be. Más szolgáltató is jó,
  ha JSON választ ad `Accept: application/json` fejlécre.

> A témaválasztás egészségügyi adatnak minősülhet (GDPR 9. cikk). A hozzájárulás
> szövege ezt lefedi, de **az adatvédelmi tájékoztatóba be kell írni** az űrlapot és
> az űrlapszolgáltatót is.

---

## Animációk

Mind kikapcsol `prefers-reduced-motion` esetén, és JS nélkül is minden látszik.

- Szekcióelemek: felúszás + enyhe elmosódásból élesedés (`.reveal`).
- Nagy címek (`.split`): szavanként felúsznak; a felolvasó az `aria-label`-ben az egész mondatot kapja.
- Fotók: alulról kinyíló maszk, a kép közben a helyére ül.
- Eyebrow-k előtti vonal, sötét sáv vonala, idővonal: kirajzolódnak.
- Képsáv: enyhe parallax; fejléc alján olvasási csík — CSS scroll-driven animációval,
  ahol a böngésző nem támogatja, egyszerűen elmarad.
- GYIK: lágy nyitás (`::details-content`, Chrome 131+), máshol azonnali.
- Mobil menü sorai egymás után úsznak be; űrlap: kiterülő aláhúzás fókuszra, chip-ek, pipa-animáció.

---

## Logó — „Sárkányfarok”

Egyetlen mozdulattal húzott, elvékonyodó S, a felső végén sárgaréz ponttal; mellette kézzel
rajzolt monoline versál felirat. Minden forma útvonal, nincs betűtípus-függés.

| Fájl | Mire |
|---|---|
| `assets/img/logo/scialla-felirat.svg` / `-vilagos.svg` | csak a felirat: fejléc, lábléc, megosztási kép (ahol a jel máshol látszik, ne legyen két S egymás mellett) |
| `assets/img/logo/scialla-logo.svg` | fekvő logó (jel + felirat) világos háttérre, önálló használatra |
| `assets/img/logo/scialla-logo-vilagos.svg` | fekvő logó sötét háttérre, önálló használatra |
| `assets/img/logo/scialla-jel.svg` / `-vilagos.svg` | csak a jel (hero, kis felületek) |
| `assets/img/favicon.svg` | böngészőfül; apró méretre enyhén megvastagított jel |
| `assets/img/apple-touch-icon.png`, `icon-192.png`, `icon-512.png` | telefonos ikonok (`site.webmanifest`) |
| `assets/img/og-image.png` | 1200×630 megosztási kép |
| `_logo/export/facebook-profilkep.png` | 720×720 Facebook-profilkép (körre vágva is jó) |
| `_logo/export/facebook-boritokep.png` | 1640×624 Facebook-borító, a tartalom a mobilon is látszó középen |

Színek: jel `#1F2A28`, pont `#7F6440`; sötét alapon `#E8E9E5` és `#C4A574`.
A PNG-k a `_logo/render/*.html` lapokból készülnek headless Edge-dzsel (a `_logo` nem kerül fel a deployra).
Az irányok összevetése: `_logo/index.html`.
