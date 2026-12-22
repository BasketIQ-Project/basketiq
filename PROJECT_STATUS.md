# BasketIQ — Project status and handoff

Checkpoint: 2026-12-21. This is a record of the conversation-confirmed state, not a live audit of GitHub. Reconcile it with the repository and board before working. Update through a reviewed PR after meaningful milestones.

## Context and agreed decisions

- BasketIQ is a learning/portfolio project by Gabino and Unai: two intermediate C#/.NET developers, 10 h/week each. No prior AWS experience; AI coding-assistant experience. Free-first; courses and labs during individual time, collaborative work during joint sessions.
- Scope: responsive supermarket shopping price comparison for Uruguay, beginning with product search, store price comparison, quantity, effective price and simple eligible promotions. No competitor research or commercial validation. Bank discounts and more sophisticated features come in later iterations.
- Stack approved: Next.js + TypeScript, ASP.NET Core/C#, PostgreSQL, Claude through Amazon Bedrock, AWS, Docker, Terraform, GitHub Actions.
- Prefer a modular monolith and monorepo; detailed architecture, exact SDK/dependency versions, database schema, AI model/region and deployment costs are not yet decided.
- GitHub organisation: https://github.com/BasketIQ-Project
- Repository: https://github.com/BasketIQ-Project/basketiq
- GitHub Flow; public repo to showcase portfolio. README in English described planned goals/stack; no implementation claims.

## Initial joint session — confirmed in chat

- [x] MVP scope discussed and accepted.
- [x] Stack agreed, including Next.js instead of plain React/Vite and PostgreSQL rather than SQL Server.
- [x] BasketIQ name selected.
- [x] Organisation and repository created.
- [x] Repository visibility changed from private to public because the Free organisation's ruleset would not be enforced on a private repository.
- [x] main protection configured as described: pull request required, one peer approval, block force pushes and deletion, dismissal of stale approvals and conversation resolution; CI required checks deferred until workflows exist.
- [x] Initial README PR reviewed and reported successful by Gabino.
- [ ] Confirm Unai's organisation/repository access and administrative role if not already checked.
- [ ] Verify MIT licence is present only if both accept it.
- [ ] Confirm GitHub Projects board was created and issues assigned; not reported completed yet.
- [ ] Add these shared handoff files through a normal PR and peer review.
- [ ] No application scaffold, imported dataset, AWS account resources, deployed infrastructure, integrated AI or formal certification is confirmed complete.

## Agreed next work (do not assume completed)

Joint: create/confirm a GitHub Projects Board called BasketIQ Development with statuses Backlog, Ready, In Progress, In Review and Done. Add real repository issues and assign them.

Individual:
| Task | Assignee | Estimate |
| --- | --- | --- |
| Complete AWS Cloud 101 — Gabino | Gabino | 2–3 hours |
| Complete AWS Cloud 101 — Unai | Unai | 2–3 hours |
| Explore SIPC open data and document its structure | Gabino | 2 hours |
| Set up .NET, Node.js and Docker development environment | Unai | 2 hours |

AWS learning: register individually in AWS Educate and AWS Skill Builder. Complete Cloud 101 or equivalent introductory path; track any earned badges accurately. No need to open a paid AWS account for the first introductory labs.

Gabino data task: download the SIPC resources (products, establishments, price observations, metadata, methodology). Document actual fields/relationships, coverage dates, price and offer semantics, currency, licence/attribution, a small representative sample and missing data. Do not commit large or unverified datasets; avoid claiming live prices. Source: https://catalogodatos.gub.uy/dataset/defensa-del-consumidor-sistema-de-informacion-de-precios-al-consumidor-2026

Unai environment task: verify Git, a supported .NET SDK, Node.js for Next.js, Docker/Compose and access to repository; record exact versions and OS-specific issues. Do not scaffold the entire application or provision AWS yet. Ensure the setup is reproducible for both developers (Gabino uses macOS on Apple Silicon). Agree versions in next joint session.

Next joint session: review coursework and findings; decide the narrow first vertical slice, database schema only after inspecting data, architecture boundaries and initial scaffolding plan. Create engineering issues with acceptance criteria and assign one small PR per developer.

## Roadmap (illustrative, not a committed schedule)

1. Project setup, shared workflow, AWS fundamentals and data inspection.
2. Local reproducible environment, minimal architecture and first data import.
3. API for product search, store observations and deterministic ranking.
4. Next.js search/result UI and first working vertical slice.
5. Promotion rule engine and tests (direct discounts and quantity rules); bank eligibility later.
6. Claude on Bedrock: structured extraction from selected authorised promotion samples, validation and small evaluation dataset.
7. Scheduled/asynchronous ingestion if justified (S3, Lambda/EventBridge/SQS candidates).
8. Cost-checked AWS deployment, IAM and observability.
9. CI/CD and Terraform reproduction; extend test coverage, security and metrics through all earlier stages.
10. Publish documented demo and portfolio artifacts; consider basket optimisation, product matching, receipts, ratings, alerts and additional categories later.

Goal: first limited local demo roughly 4–6 weeks at 20 person-hours/week if data/setup allow; not a deadline. Expand in later increments, prioritising practical learning over feature count.

## Shared session handoff format

- Date / active issue and PR / developer:
- What was agreed (or proposed, pending review):
- What was changed:
- Verification (commands and results; state when not run):
- Blockers / uncertainties / costs:
- Next action and responsible developer:

GitHub issues and PRs record live work; this file is a concise milestone checkpoint. Do not duplicate private conversations or expose secrets in the repository.
