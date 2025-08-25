All .cs scripts under here start with a definer: "public class CPHInline<number> : CPHInlineBase"
This is to avoid the local dev setup to go crazy and throw compile errors when there's none.

When importing into streamerBot you should remember to restructure the definer as
"public class CPHInline"