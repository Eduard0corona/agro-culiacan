# agro-culiacan

Plataforma que conecta a vendedores del campo agrícola de Culiacán directamente con compradores: publicar ofertas, comprar en línea con el pago dentro de la plataforma y medir las ventas cerradas del piloto.

Es el proyecto piloto de la fábrica de software [ForgeMind](https://github.com/Eduard0corona/Forgemind) ([PLAN-003](https://github.com/Eduard0corona/Forgemind/blob/main/docs/PLAN-003-Fabrica-con-agentes.md), Q3).

## Documentos

- **Spec:** [SPEC-002](https://github.com/Eduard0corona/Forgemind/blob/main/docs/specs/SPEC-002-plataforma-agricola-culiacan.md). La escribió `/discovery` con las respuestas del propietario. Dictamen: GO_WITH_CONDITIONS.
- **Plan:** [PLAN-004](https://github.com/Eduard0corona/Forgemind/blob/main/docs/plans/PLAN-004-plataforma-agricola-culiacan.md). Lo escribió `/plan` y cubre la fase 1, que corre en local.
- **Tareas:** los [issues](https://github.com/Eduard0corona/agro-culiacan/issues) de este repositorio. Los creó `/tasking`, uno por tarea del plan, con sus criterios y dependencias.

## Estado

**Fase 1, en local.** El MVP corre en la PC del propietario. El procesador de pagos va en modo de prueba, así que no se mueve dinero real (SPEC-002, AC-010). Abrir a usuarios reales depende de una decisión pendiente del propietario sobre el despliegue (Q4 de PLAN-003).

## Stack

API en ASP.NET Core con .NET 10, EF Core con SQLite y web en React con Vite y TypeScript (PLAN-004, D01 y D02).

## Desarrollo

- .NET 10: `dotnet test Agro.slnx -m:1`
- Web (Node 22.12 o posterior, en `web/`): `npm ci`, `npm run build` y `npm test`

La CI de GitHub Actions (`.github/workflows/ci.yml`) corre las dos suites en cada PR a `main`.
