# KR Desktop Hub Widget Responsive Width and Compact Height Development Guide v1.0

## Status

```text
Binding Widget UI engineering guide
Applies to every current and future KR Desktop Hub Widget
```

## 1. Design objective

The KR Desktop Hub popup is a vertically stacked productivity surface.

Screen space is scarce.

Each Widget must deliver maximum useful information and control with minimum practical height.

The target is:

```text
dense
legible
quiet
fast to scan
stable under resizing
```

The target is not:

```text
cramped
tiny
decorative
wasteful
fragile
```

## 2. Width contract

```text
default width:
600 DIP

minimum width:
600 DIP

primary design width:
600 DIP

mandatory acceptance width:
600 DIP
```

All required UI and all required functionality must fit at 600 DIP.

A Widget must not:

```text
require a width below 600 DIP
design a special narrow mode below 600 DIP
request CoreHost width changes
reset an Owner-adjusted CoreHost width
```

## 3. Above-600 responsive contract

Every Widget must include an above-600 UI plan.

This does not mean stretching every element.

Use additional width to improve the layout hierarchy.

Preferred responses:

```text
increase useful columns
reduce wrapped text
move related controls into one horizontal row
lengthen time bars or charts
place summary blocks side by side
reduce total vertical rows
preserve or reduce Widget height
```

Avoid:

```text
larger decorative padding
larger blank margins
needless font inflation
new vertical sections merely because more width exists
```

## 4. Responsive modes

Every Widget must document at least:

```text
Mode A:
600-DIP baseline

Mode B:
one reviewed layout above 600 DIP
```

Complex Widgets may define more modes.

Recommended starting pattern:

```text
baseline:
600–719 DIP

wide:
720–899 DIP

extra-wide:
900 DIP and above
```

These are initial review bands, not universal hard-coded breakpoints.

The Widget team may change them when content measurement proves a better breakpoint.

## 5. Vertical-efficiency rule

Every Widget must challenge its own height.

Before approval, review every row and ask:

```text
Does this row carry unique information?
Can related controls share one row?
Can secondary actions move into a context menu?
Can a temporary workflow move into a floating dialog?
Can explanatory text become a tooltip?
Can a repeated label be removed?
Can a wider layout reduce the number of rows?
```

## 6. Compact layout hierarchy

Preferred hierarchy:

```text
1. compact CoreHost-owned Widget header
2. primary information surface
3. compact essential controls
4. optional secondary detail
5. context-menu actions
6. CoreHost-owned floating dialogs for complex temporary workflows
```

Avoid permanent rows for actions used rarely.

## 7. Height metadata

Each Widget specification must declare:

```text
preferredExpandedHeightDipAt600
minimumCollapsedHeightDip
maximumRecommendedExpandedHeightDipAt600
wideLayoutHeightBehavior
overflowStrategy
compactnessRationale
```

Allowed `wideLayoutHeightBehavior` values:

```text
preserve
reduce
preserve-or-reduce
```

Do not use:

```text
increase-because-width-increased
```

## 8. CoreHost viewport rule

The Widget may change its own internal height.

The Widget must never resize the CoreHost outer popup.

When stacked Widget content exceeds the visible CoreHost height:

```text
CoreHost host-level ScrollViewer activates.
Owner popup height remains unchanged.
```

## 9. Readability floor

Vertical compression must stop before it harms usability.

Do not compress below a reasonable readability floor.

Preserve:

```text
clear visual grouping
readable text
stable click targets
keyboard focus visibility
screen-reader labels
status clarity
sufficient separation between destructive and non-destructive actions
```

## 10. Required prototype package

Before production code, each Widget must include:

```text
600-DIP HTML/CSS/JavaScript prototype
at least one above-600 HTML/CSS/JavaScript prototype
side-by-side comparison note
height-budget note
responsive-breakpoint note
manual review checklist
```

## 11. Required automated tests

```text
baseline-600 rendering
minimum-width assumptions
wide-mode rendering
wide-mode no-height-inflation
collapse compactness
expand no-outer-resize
collapse no-outer-resize
refresh no-outer-resize
overflow host scrolling
```

## 12. Required Owner acceptance

At minimum:

```text
review at 600 DIP
review above 600 DIP
manually widen CoreHost
confirm Widget improves rather than merely stretches
confirm Widget remains compact
confirm Expand does not change outer width or height
confirm Collapse does not change outer width or height
confirm stacked overflow scrolls
```
