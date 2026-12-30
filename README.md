# Editorial Reviewer

[Version 0.2.0](releases/0.2.0.md) uses SDK 5.80.0 for shared ticket discussions and recovery within existing permissions.

**Julian Costa** · [C-Sweet agent release](https://github.com/CrosswiredStudios/CSweet.Agent.Content.EditorialReviewer/releases/latest)

Independent agent for sourced short-form lessons. Configure the reasoning provider and model, grant the manifest's tracked work permissions, and hire the agent under a unique employee name. In the producer conversation use `Review CODE | employee name`. The reviewer only evaluates a tracked, scoped packet from another employee. Direct chat explains how to request a review.

A compatible producer shares a packet starting with `Editorial review v1` on its own line followed by the board including source notes and audience captions. The 4,000-character maximum matches tracked delegation. The agent evaluates the claims against the supplied evidence, visual directions, age appropriateness and safety. It cannot fetch the source or inspect the final media. A human must verify both.

The model authors a verdict and reason. Code binds the finding to the assignment and SHA-256 of the exact instruction. A completed chat turn must contain the persisted report before work can complete. Both verdicts complete the review job. Only a clear verdict permits production. The producer checks the actual completed update on Show. Malformed output after one correction requires revision.

Run `dotnet test -c Release --filter Category=AgentHarness` for public callback tests. The C-Sweet creator workflow suite exercises real turn leasing, restart and revision checks. Deploy only via a reviewed release.

[Version 0.1.4](releases/0.1.4.md) · The guide and declined requests describe the accepted source and caption labels, packet limit and exact script-bound reply format.
