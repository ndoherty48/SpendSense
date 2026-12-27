# ADR 0006: Wide and folded layouts

- Status: Accepted
- Date: 2026-12-27
- Amends: [ADR 0001](0001-ledger-noir.md) (decision 3: where the side rail starts and where the add button sits)

## Context

ADR 0001 has two layouts: a phone layout, and from 768px a side rail beside one centred column. An unfolded
foldable is often narrower than 768px, so it gets a stretched phone. Where the rail does appear, the add button
floats bottom right and covers page content, and half the window stays empty.

Foldables also have a half-folded position that no web layout sees by itself: the app has to ask the platform.
Android reports it through Jetpack WindowManager, and iOS from 27.1, for iPhone Duo.

## Decision

### 1. Window size decides the layout, not the kind of device

| Window | Layout |
|---|---|
| Under 600px wide | Today's phone layout: floating pill bar and add button |
| 600px and wider | Side rail with the add button at its top, one centred column |
| At least 840px wide and 600px tall | Side rail and two panes |
| 600px and wider, 480px tall or less | A compact rail; one column |

This covers foldables, tablets, iPad, Mac and Windows with one set of rules. The height rule keeps phones held
sideways out of two panes. The five tabs of ADR 0001 don't change at any size.

### 2. Two panes on every main screen

- The panes meet at the middle of the window, with a 24px gap. That is where the fold sits when the app fills a
  foldable that opens like a book, and it needs no hinge data.
- Lists stay on the left and the selected item is shown on the right, read-only, with Edit and Delete. Accounts
  shows its existing detail page. The Dashboard, Trends and More split their own content.
- Row delete buttons are hidden where the pane has its own Delete.
- The selection is in the address (`/transactions?selected=12`), so folding, unfolding, going back and returning
  from Edit keep it. Existing page addresses don't change.

### 3. Add and Edit stay full pages

They open on their own page at every size, never in a pane. The same page stays on screen when the device folds,
so nothing typed is lost.

### 4. Half folded, for Add transaction and Trends only

When the fold runs across the screen, like a small laptop, these two pages put what you look at above the fold and
what you touch below it. Every field stays available; a keypad replaces the on-screen keyboard for the amount only.
Held like a book, a half-folded device uses the normal two panes. Without fold data, nothing changes.

The platform code reports the fold through one injected interface, so pages and tests never call a platform API.

## Alternatives considered

- **Two panes only on foldables.** Rejected: tablets and desktops have the same empty space, and it needs device
  detection.
- **Edit in the right pane.** Rejected for now: a form that moves between a pane and a full page while the device
  folds must carry its unsaved values across.
- **Splitting at the reported fold.** Rejected: it needs platform data for a position that is already the middle.
- **Five items with the add button in the bar, and Trends under More.** Rejected: it would change navigation on
  every phone.
- **Microsoft.Maui.Controls.Foldable for the fold position.** Its 11.0.20 build contains no iPhone hinge support, and
  its layouts are for native controls, not a web view.

## Consequences

- Apple advises against a separate layout per fold position. The half-folded pages go against that on purpose, and
  limit the cost by keeping the same fields and actions.
- The iPhone part needs a Mac with an Xcode that includes the iOS 27.1 SDK or later. iPhone Duo's screen sizes are
  unconfirmed, so whether it reaches two panes has to be measured first.
- Each list page gains a read-only detail component to keep in step with its form.
