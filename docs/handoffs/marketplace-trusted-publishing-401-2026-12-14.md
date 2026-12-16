# Marketplace Trusted Publishing 401 (0.6.1024) - investigation handoff

Date: 2026-12-14. Run: publish release 49354840108 (for 0.6.1024, main build 49354656550).

## Failure

Step "Publish VS Code extension to Marketplace" (`vsce publish --oidc`, @vscode/vsce@4.1.1):

```
Marketplace OIDC token exchange failed with 401 Unauthorized:
{"userMessage":"The token could not be exchanged for the specified publisher.",
 "publisherName":"willehrendreich"}
```

NuGet (OIDC, same run, minutes later), the GitHub release, and Open VSX all
published. Only the Marketplace exchange failed, so 0.6.1024 is not on the
VS Code Marketplace.

## What is proven

- The identical job shape succeeded for 0.6.1023 on 2026-12-08 (publish run
  48174748377: "Published willehrendreich.sagefs v0.6.1023") and on
  2026-12-06 twice. Trusted Publishing was switched in on 2026-11-17
  (4c793312).
- Between the Dec 8 success and the Dec 14 failure, the job-relevant lines
  of `.github/workflows/publish.yml` did not change (diff 6e87b7cb..2c6c4475
  touches only the dotnetup SDK step). Same vsce pin (4.1.1, still latest),
  same package.json publisher (`willehrendreich`), same self-hosted runner,
  same workflow_run trigger on master, repo is PUBLIC.
- Repo-side claims today: repository owner `WillEhrendreich`, repository
  `SageFs`, workflow `publish.yml`, job runs in NO GitHub environment,
  `id-token: write` present, no PAT read anywhere.
- Therefore the mismatch is not in the workflow file. It is in the
  Marketplace-side policy (edited, recreated, or expired between Dec 8 and
  Dec 14) or in upstream Marketplace/GitHub exchange behavior in that
  window. The policy itself is only visible in the Marketplace UI under the
  owner's Microsoft account; it was not inspected from here.

## Owner action (exact values)

In https://marketplace.visualstudio.com/manage, open publisher
`willehrendreich`, select **Trusted Publishing**, and check the policy that
0.6.1023 published under. Its fields must be exactly:

- Repository owner: `WillEhrendreich`
- Repository: `SageFs`
- Workflow: `publish.yml`
- Environment: EMPTY (the job runs in no GitHub environment; if the policy
  names an environment, the exchange will keep failing 401)

Also check the policy's status and last-use time on that page. If the
policy is missing, expired, or shows any field above differently, recreate
or correct it with exactly those values. Note the lifecycle from the
official docs: for a private repository the first successful exchange must
happen within 48 hours or the policy expires; this repository is public,
so that rule should not apply, but the status shown on the page decides.

After the policy is corrected, rerun publish run 49354840108 (or dispatch
publish.yml with source_run_id 49354656550). The job is idempotent
(--skip-duplicate everywhere); NuGet, Open VSX, and the GitHub release
already carry 0.6.1024 and will skip.

## Repo-side hardening committed locally (not pushed)

03ea60d1 pins the claims above in ReleaseRulesTests (no `environment:` key,
manifest publisher `willehrendreich`) beside the existing --oidc pin, and
the failure step now prints the exact expected policy values. Ratchets
Trusted (593/593) after it. It is deliberately not pushed yet: pushing to
master would chain main build into a publish attempt before the policy is
corrected.

## Update same day: retry failed identically, claims captured

Owner verified the policy in the UI: Active, GitHub Actions,
owner `WillEhrendreich` #55286472, repo `SageFs` #1158101094, workflow
`publish.yml`, no environment, last used 12/8/2026. Both numeric IDs
match GitHub's API exactly, and the repository OIDC customization is the
default legacy subject (created 2026-02-14, `use_immutable_subject=false`).

Publish run 49354840108 was retried once (attempt 2, 18:36Z): identical
401. A temporary diagnostic step added for the 0.6.1025 publish run
49398018693 printed the presented claims (payload only, never the token):

- iss `https://token.actions.githubusercontent.com`, aud `marketplace.visualstudio.com`
- sub `repo:WillEhrendreich/SageFs:ref:refs/heads/master` (owner masked by log secret-masking)
- repository_id `1158101094`, repository_owner_id `55286472`
- workflow_ref `WillEhrendreich/SageFs/.github/workflows/publish.yml@refs/heads/master`
- event_name `workflow_run`, ref `refs/heads/master`, runner_environment `self-hosted`
- no environment claim

The exchange in that same run still returned 401. Every claim matches
the policy fields as displayed, and the same claims shape succeeded on
2026-12-08. This now points at the Marketplace exchange/matcher side,
not the workflow or the visible policy fields.

### Microsoft support escalation (draft, owner to submit)

Subject: VS Code Marketplace Trusted Publishing exchange returns 401 for
a policy whose claims match, after succeeding on 2026-12-08.

Publisher `willehrendreich`, extension `willehrendreich.sagefs`.
GitHub repository WillEhrendreich/SageFs (id 1158101094, owner id
55286472), workflow publish.yml, job with id-token: write and no
environment. Policy shown Active in the publisher Trusted Publishing
page, last used 12/8/2026.

vsce 4.1.1 `publish --oidc` exchanges a GitHub OIDC token
(audience marketplace.visualstudio.com) at
POST /_apis/gallery/token?api-version=7.2-preview.1 and receives
401 {"userMessage":"The token could not be exchanged for the specified
publisher.","publisherName":"willehrendreich"}.

Failing runs: 49354840108 attempt 1 (2026-12-14T18:01Z) and attempt 2
(18:36Z), and 49398018693 (21:32Z). Last success: publish run
48174748377 on 2026-12-08T22:18Z with the identical workflow job shape.

Presented claims on the latest run: iss token.actions.githubusercontent.com,
aud marketplace.visualstudio.com, sub
repo:WillEhrendreich/SageFs:ref:refs/heads/master, repository_id
1158101094, repository_owner_id 55286472, workflow_ref
WillEhrendreich/SageFs/.github/workflows/publish.yml@refs/heads/master,
event_name workflow_run, no environment claim.

NuGet Trusted Publishing from the same job succeeds minutes later, so
GitHub token issuance is healthy. No workflow, publisher, or policy
field changed between the Dec 8 success and the Dec 14 failures on the
repository side. Please check the policy record and exchange matcher
for publisher willehrendreich and advise what claim condition is
failing.

## 2026-12-16: an upstream issue reports the same regression

microsoft/vsmarketplace#2392 ("Trusted Publishing: vsce --oidc fails with 401
'The token could not be exchanged for the specified publisher' though the
policy matches") reports the identical symptom: vsce 4.1.1, GitHub Actions,
no environment, policy matching, `--oidc` working until 2026-12-08 and failing
since 2026-12-11, and a deleted-and-recreated policy that still shows
"Last used: Never". It is open, typed Type:Bug, Priority:2, with no Microsoft
reply yet. Support suggested a reusable workflow in another repository, which
is not that reporter's setup either (that is #2390).

This agrees with our evidence: the failure began in the same window for more
than one publisher, and our presented claims match the policy. It is an
upstream exchange/matcher regression, not a configuration error.

Ready-to-post data point for #2392 (owner to post, no token or secret in it):

```
Same failure here, also starting between 2026-12-08 and 2026-12-14:
publisher willehrendreich, extension willehrendreich.sagefs, workflow
publish.yml, no environment. The policy shows Active, last used 12/8/2026,
and the presented OIDC claims match it field for field (repository
WillEhrendreich/SageFs, ids 1158101094 / 55286472, workflow_ref
.../publish.yml@refs/heads/master, aud marketplace.visualstudio.com,
no environment claim). NuGet trusted publishing from the same job
succeeds, so token issuance is healthy. 401 on the exchange in publish runs
49354840108 (both attempts), 49398018693 and the 0.6.1025 run, vsce 4.1.1.
```

If Microsoft does not answer, the one untested Marketplace-side variable is
the Environment field: create a GitHub environment on the repository, put
`environment: <name>` on the publish job, and set the policy's Environment to
the same name. That needs a publish dispatch on the self-hosted runner, so it
waits for a quiet machine; it is a workaround attempt, not a diagnosis.

## Residuals

- VS Code Marketplace 0.6.1024: unpublished until the policy check above
  passes and the publish job is rerun.
- Copilot Setup Steps also failed on this push (NU1403 package hash on the
  GitHub-hosted runner, twice); the self-hosted main build passed with the
  same lock files. Unrelated to this failure.
