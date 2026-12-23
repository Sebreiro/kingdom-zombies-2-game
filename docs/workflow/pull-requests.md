# Pull requests

Change `main` only through a pull request, and merge only when CI is green. Then `main` always passes the [gate](checks.md).

GitHub enforces this. `main` is a protected branch: it takes a change only after the check of the [CI workflow](../../.github/workflows/checks.yml) has passed on it, for the owner of the repository too.

## Steps

1. Create a branch from `main`: `feature/<short-name>` for new work, `fix/<short-name>` for a correction.
2. Open a draft pull request early, as soon as the first commit is pushed. The description says what the change is for.
3. Commit in small steps. Each commit message starts with one line in the imperative that says what the commit does: "Add wave schedule to Core".
4. Run the [gate](checks.md#the-gate) before each push.
5. When the work is complete and CI is green, rewrite the description and mark the pull request ready for review.
6. The owner of the repository merges it.

## The description

A reviewer should not need the conversation that produced the change. The [template](../../.github/pull_request_template.md) has the four headings. Write:

- **What and why**: the goal in two or three sentences.
- **What changed**: the main parts, in the order a reviewer should read them.
- **How it was checked**: the commands you ran and their result.
- **Decisions to look at**: choices the reviewer may want to question, with a link to the decision page if there is one.

## What a review looks at

The gate checks style, structure, references and links. A reviewer checks what it cannot:

- The code is in the right project and follows the [conventions](../code/conventions.md).
- New behavior has a test that fails without it.
- Each [exemption](../code/rules.md#exemptions) has a reason that holds.
- The pages the change touches are still true.

## Keep it reviewable

- One pull request does one thing. A refactoring that the feature needs goes in its own pull request first.
- A change to a rule in `.editorconfig` goes in its own pull request, together with the reformatting it causes.
- Update the documentation the change makes wrong in the same pull request: see [documentation](documentation.md).
- Do not commit generated files: the `.godot/` folder, `bin/` and `obj/`. Do commit the `.uid` and `.import` files Godot writes next to scripts and assets.
