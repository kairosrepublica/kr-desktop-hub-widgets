# Next valid action

## Widget 01 only

Run the private `KR World Time-Space v0.1.0` build-first publisher from the AI co-coder handoff.

The publisher will:

```text
validate the exact public candidate
build the complete Windows solution in isolated staging
run WidgetFrame policy tests
run World Time-Space tests
run PreviewShell smoke replay
build and validate kr.world-time-space-0.1.0.krwidget.zip
update the Widgets repository
push one scoped commit
verify origin/main
print the local test-package path and SHA-256
```

## Hard stop

Do not begin KR Trading Clock until KR World Time-Space passes the CoreHost install acceptance gate.
