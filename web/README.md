# Nicole Arce · Coach de Fitness & Bienestar

Landing page **mobile-first** para una marca personal de coaching fitness y
bienestar. Recreación mejorada del sitio original (link-in-bio) tomando como
referencia de estilo un sitio de coaching premium.

## ✨ Características

- **100% mobile-first** con mejora progresiva a tablet/desktop.
- Tema visual **"Glow"**: fondo oscuro cálido + gradientes coral/dorado.
- Tipografía editorial (Fraunces) + UI limpia (Inter).
- Menú móvil a pantalla completa con animación de hamburguesa.
- **Reveal on scroll** (IntersectionObserver) con cascada escalonada.
- Contadores animados de estadísticas.
- Carrusel de testimonios con scroll-snap y dots dinámicos.
- Barra de progreso de lectura y **CTA fijo** en móvil.
- Secciones: Hero, Stats, Sobre mí, Programas, Resultados, Planes, FAQ, CTA.
- Accesible: `prefers-reduced-motion`, foco visible, roles ARIA.
- **Sin dependencias JS** ni build. HTML/CSS/JS puro.

## 📁 Estructura

```
web/
├── index.html
├── netlify.toml
└── assets/
    ├── css/styles.css
    └── js/main.js
```

## 🚀 Uso local

Al ser estático, basta con abrir `index.html` o servirlo:

```bash
cd web
python3 -m http.server 8080   # http://localhost:8080
```

## 🌐 Despliegue (Netlify)

- **Publish directory:** `web`
- No requiere build. `netlify.toml` ya incluye cabeceras y caché.

## 🔧 Personalización rápida

| Qué | Dónde |
|-----|-------|
| Colores / tema | variables `:root` en `assets/css/styles.css` |
| Textos y secciones | `index.html` |
| WhatsApp / redes | enlaces `href` en la sección `#contacto` y footer |
| Precios de planes | sección `.plans` en `index.html` |

> Sustituye el número de WhatsApp (`wa.me/000000000`) y los enlaces de redes
> por los reales antes de publicar.
