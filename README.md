# TikMatch

## Tailwind CSS

Tailwind CSS v4 is built locally for the ASP.NET Core MVC app. From `TikMatcher/`, run
`npm install` once, then use `npm run css:watch` while developing (in a separate
terminal from `dotnet run`). For a deployable/minified stylesheet, run
`npm run css:build`; this generates `wwwroot/css/site.css`, which the shared layout
serves. The source theme and Tailwind directives are in `wwwroot/css/styles.css`.