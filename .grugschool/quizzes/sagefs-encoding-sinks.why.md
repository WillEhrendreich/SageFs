## q-escape-once

Sink.signal first encodes the value as a JavaScript string literal, then encodes the resulting attribute value. The first stage protects the script context, and the second protects the HTML attribute around it.
## q-user-text-type

The type is the gate: a raw string cannot reach a sink call, so every outside value is named as text at the call site.
