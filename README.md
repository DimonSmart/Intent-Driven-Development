# Intent-Driven Development — portable package preview

Release candidate: 2.0.120, generated from [source commit 2cb25bd](https://github.com/DimonSmart/Intent-Driven-Development/commit/2cb25bdd97ca1db1fd944a73e42125d082e3a94c).

- `plugins/agent-plugins/idd-intent` — core IDD (21 skills)
- `plugins/agent-plugins/idd-factory` — optional Factory (5 skills; install the matching Intent package)

Each directory is a portable [Agent Plugins 1.1.0](https://agent-plugins.org/) package.
This branch is a tested package preview, not a tagged GitHub release. Normal
releases publish the same paths on the marketplace branch.

The package format does not guarantee client runtime support. Follow the
skill invocation/exposure metadata; Factory requires fresh native nested
agents and reliable blocking terminal waits.
