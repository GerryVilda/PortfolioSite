# Portfolio Site Setup Guide

## What's Been Done ✅

Your portfolio site has been completely restructured as a single-page application with:

1. **Navigation Header** - Sticky navigation with links to HOME, ABOUT, PROJECTS, and CONTACT
2. **Hero Section** - Introduction with your photo and download CV button
3. **About Section** - Biography, experience, and education timeline
4. **Projects/Skills Section** - Certificates and software skills showcase
5. **Contact Section** - Contact form with email and Instagram icons

## Design Features

- **Color Scheme**: Pink/purple backgrounds (#f3e0f3, #f7f3f7) with brown text (#6b4114)
- **Smooth Scrolling**: Navigation links smoothly scroll to each section
- **Responsive Design**: Mobile-friendly layout that adapts to all screen sizes
- **Clean Layout**: Professional card-based design for experience and education

## How to Add Your Images

1. Navigate to: `PortfolioSite\wwwroot\images\`
2. Add the following images:
   - `profile.jpg` - Your profile photo
   - `ps.png`, `lr.png`, `canva.png`, `excel.png`, `blender.png`, `ae.png` - Software logos
   - `mail.png`, `instagram.png` - Contact icons

## How to Run

```bash
cd "C:\Users\Gerry Vilda\source\repos\PortfolioSite\PortfolioSite"
dotnet run
```

Then open your browser to: `https://localhost:5001` (or the URL shown in the console)

## Navigation

When you click on the navigation links (HOME, ABOUT, PROJECTS, CONTACT), the page will smoothly scroll to the corresponding section. All content is now on one continuous page - exactly as shown in your screenshots!

## What Changed

- Replaced the default Bootstrap layout with a custom design
- Moved all portfolio content from the Portfolio controller to the Home page
- Created a cohesive single-page layout
- Added smooth scrolling JavaScript
- Implemented your exact color scheme and styling
- Made the navigation sticky so it stays at the top when scrolling
