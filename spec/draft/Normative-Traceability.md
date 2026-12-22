# Draft V2 normative traceability

This ledger covers the original draft at paragraph, list item, table row, or fenced-block granularity, including prose without RFC keywords. Every keyword occurrence is listed in source order; several clauses may share a span to preserve their common lead-in or exceptions. Review the linked text together with its surrounding scope. Except for structural/editorial entries and section-link changes, the mapped wording is preserved.

Baseline SHA-256 (LF-normalized): `712e9849fa4bfd3bd48e0da19f54870f92850c2b40084f3076875e7efeb92af7`

Run `node spec/scripts/check-draft-v2.mjs` for mechanical parity. Passing means text coverage and declared cross-reference mappings are consistent; it does not certify that relocation preserved every contextual implication. Review contextual changes in the draft PR.

## Context review

- The closed set, ordering, and capability subsetting remain shared. Each original lifecycle matrix row moves intact to its own hook; only the table headers repeat.
- The original §3 timing, §4 request, and §5 response/verdict sections have the **Pure Specification** label. That scope is retained for each hook and for the separately headed Verdict section. The capability-subsetting label remains **Default Implementation**.
- Optional-field guidance and response validity apply from the shared sections to all eight hooks; the hook pages point to their individual generated wire shapes. Post-model tool identifiers and post-tool transformed arguments stay with their original requests.
- Shared failure, approval, streaming, and conformance text retains its original grouping. Point-local Behavior links are navigation, not additional requirements. No normative wording changes are accepted by this checker.

## Requirements and supporting text

| ID | Original lines | V2 destination and lines | Classification | RFC 2119/8174 occurrences |
| --- | --- | --- | --- | --- |
| AH-0003 | [3-8](AGENT-HOOKS-DRAFT.md#L3-L8) | [draft-v2](Agent-Hooks-Draft-V2.md#draft-v2) 7-12 | Preserved block | - |
| AH-0010 | [10-18](AGENT-HOOKS-DRAFT.md#L10-L18) | [draft-v2](Agent-Hooks-Draft-V2.md#draft-v2) 14-22 | Keyword clauses | MUST |
| AH-0022 | [22-23](AGENT-HOOKS-DRAFT.md#L22-L23) | [draft-v2](Agent-Hooks-Draft-V2.md#draft-v2) 24-25 | Preserved block | - |
| AH-0049 | [49](AGENT-HOOKS-DRAFT.md#L49) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 47 | Preserved block | - |
| AH-0051 | [51-54](AGENT-HOOKS-DRAFT.md#L51-L54) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 49-52 | Keyword clauses | MUST |
| AH-0056 | [56-57](AGENT-HOOKS-DRAFT.md#L56-L57) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 54-55 | Keyword clauses | MUST |
| AH-0058 | [58-59](AGENT-HOOKS-DRAFT.md#L58-L59) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 56-57 | Keyword clauses | MUST |
| AH-0060 | [60-61](AGENT-HOOKS-DRAFT.md#L60-L61) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 58-59 | Keyword clauses | MUST |
| AH-0062 | [62](AGENT-HOOKS-DRAFT.md#L62) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 60 | Keyword clauses | MUST |
| AH-0063 | [63-64](AGENT-HOOKS-DRAFT.md#L63-L64) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 61-62 | Preserved block | - |
| AH-0065 | [65-66](AGENT-HOOKS-DRAFT.md#L65-L66) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 63-64 | Preserved block | - |
| AH-0068 | [68-71](AGENT-HOOKS-DRAFT.md#L68-L71) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 66-69 | Preserved block | - |
| AH-0073 | [73-74](AGENT-HOOKS-DRAFT.md#L73-L74) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 71-72 | Preserved block | - |
| AH-0076 | [76-79](AGENT-HOOKS-DRAFT.md#L76-L79) | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) 74-77 | Keyword clauses | MUST |
| AH-0084 | [84-87](AGENT-HOOKS-DRAFT.md#L84-L87) | [v2-key-words](Agent-Hooks-Draft-V2.md#v2-key-words) 83-86 | Keyword convention | MUST, MUST NOT, REQUIRED, SHALL, SHALL NOT, SHOULD, SHOULD NOT, RECOMMENDED, MAY, OPTIONAL |
| AH-0091 | [91](AGENT-HOOKS-DRAFT.md#L91) | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) 92 | Preserved block | - |
| AH-0093 | [93-96](AGENT-HOOKS-DRAFT.md#L93-L96) | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) 94-97 | Keyword clauses | SHOULD, MUST NOT |
| AH-0097 | [97-104](AGENT-HOOKS-DRAFT.md#L97-L104) | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) 98-105 | Keyword clauses | MUST |
| AH-0105 | [105-108](AGENT-HOOKS-DRAFT.md#L105-L108) | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) 106-109 | Keyword clauses | MUST NOT |
| AH-0109 | [109-112](AGENT-HOOKS-DRAFT.md#L109-L112) | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) 110-113 | Preserved block | - |
| AH-0116 | [116](AGENT-HOOKS-DRAFT.md#L116) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 119 | Preserved block | - |
| AH-0118 | [118-120](AGENT-HOOKS-DRAFT.md#L118-L120) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 121-123 | Preserved block | - |
| AH-0122 | [122-126](AGENT-HOOKS-DRAFT.md#L122-L126) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 125-129 | Keyword clauses | MUST |
| AH-0127 | [127-132](AGENT-HOOKS-DRAFT.md#L127-L132) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 130-135 | Keyword clauses | MAY |
| AH-0133 | [133-134](AGENT-HOOKS-DRAFT.md#L133-L134) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 136-137 | Preserved block | - |
| AH-0135 | [135-139](AGENT-HOOKS-DRAFT.md#L135-L139) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 138-142 | Keyword clauses | MAY |
| AH-0140 | [140-142](AGENT-HOOKS-DRAFT.md#L140-L142) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 143-145 | Preserved block | - |
| AH-0143 | [143-146](AGENT-HOOKS-DRAFT.md#L143-L146) | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) 146-149 | Keyword clauses | MUST NOT |
| AH-0152 | [152](AGENT-HOOKS-DRAFT.md#L152) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 155 | Preserved block | - |
| AH-0153 | [153](AGENT-HOOKS-DRAFT.md#L153) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 156 | Table structure | - |
| AH-0154 | [154](AGENT-HOOKS-DRAFT.md#L154) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 157 | Preserved block | - |
| AH-0155 | [155](AGENT-HOOKS-DRAFT.md#L155) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 158 | Preserved block | - |
| AH-0156 | [156](AGENT-HOOKS-DRAFT.md#L156) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 159 | Preserved block | - |
| AH-0157 | [157](AGENT-HOOKS-DRAFT.md#L157) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 160 | Preserved block | - |
| AH-0158 | [158](AGENT-HOOKS-DRAFT.md#L158) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 161 | Preserved block | - |
| AH-0159 | [159](AGENT-HOOKS-DRAFT.md#L159) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 162 | Preserved block | - |
| AH-0160 | [160](AGENT-HOOKS-DRAFT.md#L160) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 163 | Preserved block | - |
| AH-0161 | [161](AGENT-HOOKS-DRAFT.md#L161) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 164 | Preserved block | - |
| AH-0162 | [162](AGENT-HOOKS-DRAFT.md#L162) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 165 | Preserved block | - |
| AH-0163 | [163](AGENT-HOOKS-DRAFT.md#L163) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 166 | Preserved block | - |
| AH-0164 | [164](AGENT-HOOKS-DRAFT.md#L164) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 167 | Preserved block | - |
| AH-0165 | [165](AGENT-HOOKS-DRAFT.md#L165) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 168 | Preserved block | - |
| AH-0166 | [166](AGENT-HOOKS-DRAFT.md#L166) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 169 | Preserved block | - |
| AH-0167 | [167](AGENT-HOOKS-DRAFT.md#L167) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 170 | Preserved block | - |
| AH-0168 | [168](AGENT-HOOKS-DRAFT.md#L168) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 171 | Preserved block | - |
| AH-0169 | [169](AGENT-HOOKS-DRAFT.md#L169) | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) 172 | Preserved block | - |
| AH-0175 | [175](AGENT-HOOKS-DRAFT.md#L175) | [v2-interception-points](Agent-Hooks-Draft-V2.md#v2-interception-points) 543 | Preserved block | - |
| AH-0177 | [177-180](AGENT-HOOKS-DRAFT.md#L177-L180) | [v2-interception-points](Agent-Hooks-Draft-V2.md#v2-interception-points) 545-548 | Keyword clauses | MUST, MUST NOT |
| AH-0184 | [184](AGENT-HOOKS-DRAFT.md#L184) | [agent_startup-timing](Agent-Hooks-Draft-V2.md#agent_startup-timing) 606 | Preserved block | - |
| AH-0185 | [185](AGENT-HOOKS-DRAFT.md#L185) | [input-timing](Agent-Hooks-Draft-V2.md#input-timing) 640 | Preserved block | - |
| AH-0186 | [186](AGENT-HOOKS-DRAFT.md#L186) | [pre_model_call-timing](Agent-Hooks-Draft-V2.md#pre_model_call-timing) 674 | Preserved block | - |
| AH-0187 | [187](AGENT-HOOKS-DRAFT.md#L187) | [post_model_call-timing](Agent-Hooks-Draft-V2.md#post_model_call-timing) 708 | Preserved block | - |
| AH-0188 | [188](AGENT-HOOKS-DRAFT.md#L188) | [pre_tool_call-timing](Agent-Hooks-Draft-V2.md#pre_tool_call-timing) 746 | Preserved block | - |
| AH-0189 | [189](AGENT-HOOKS-DRAFT.md#L189) | [post_tool_call-timing](Agent-Hooks-Draft-V2.md#post_tool_call-timing) 780 | Preserved block | - |
| AH-0190 | [190](AGENT-HOOKS-DRAFT.md#L190) | [output-timing](Agent-Hooks-Draft-V2.md#output-timing) 818 | Preserved block | - |
| AH-0191 | [191](AGENT-HOOKS-DRAFT.md#L191) | [agent_shutdown-timing](Agent-Hooks-Draft-V2.md#agent_shutdown-timing) 852 | Preserved block | - |
| AH-0195 | [195](AGENT-HOOKS-DRAFT.md#L195) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 563 | Preserved block | - |
| AH-0197 | [197](AGENT-HOOKS-DRAFT.md#L197) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 565 | Keyword clauses | MUST |
| AH-0199 | [199](AGENT-HOOKS-DRAFT.md#L199) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 567 | Preserved block | - |
| AH-0200 | [200](AGENT-HOOKS-DRAFT.md#L200) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 568 | Preserved block | - |
| AH-0201 | [201-202](AGENT-HOOKS-DRAFT.md#L201-L202) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 569-570 | Preserved block | - |
| AH-0203 | [203-206](AGENT-HOOKS-DRAFT.md#L203-L206) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 571-574 | Keyword clauses | SHOULD |
| AH-0207 | [207-208](AGENT-HOOKS-DRAFT.md#L207-L208) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 575-576 | Preserved block | - |
| AH-0210 | [210-212](AGENT-HOOKS-DRAFT.md#L210-L212) | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) 578-580 | Keyword clauses | MAY |
| AH-0216 | [216](AGENT-HOOKS-DRAFT.md#L216) | [v2-capability-subsetting](Agent-Hooks-Draft-V2.md#v2-capability-subsetting) 586 | Preserved block | - |
| AH-0218 | [218-222](AGENT-HOOKS-DRAFT.md#L218-L222) | [v2-capability-subsetting](Agent-Hooks-Draft-V2.md#v2-capability-subsetting) 588-592 | Keyword clauses | MAY, MAY, MUST, MUST |
| AH-0228 | [228](AGENT-HOOKS-DRAFT.md#L228) | [v2-hooksrequest](Agent-Hooks-Draft-V2.md#v2-hooksrequest) 182 | Preserved block | - |
| AH-0230 | [230-231](AGENT-HOOKS-DRAFT.md#L230-L231) | [v2-hooksrequest](Agent-Hooks-Draft-V2.md#v2-hooksrequest) 184-185 | Preserved block | - |
| AH-0235 | [235-237](AGENT-HOOKS-DRAFT.md#L235-L237) | [v2-required-core](Agent-Hooks-Draft-V2.md#v2-required-core) 191-193 | Preserved block | - |
| AH-0239 | [239-241](AGENT-HOOKS-DRAFT.md#L239-L241) | [v2-required-core](Agent-Hooks-Draft-V2.md#v2-required-core) 195-197 | Keyword clauses | SHOULD |
| AH-0243 | [243-248](AGENT-HOOKS-DRAFT.md#L243-L248) | [v2-required-core](Agent-Hooks-Draft-V2.md#v2-required-core) 199-204 | Keyword clauses | MUST NOT, MUST NOT |
| AH-0252 | [252-254](AGENT-HOOKS-DRAFT.md#L252-L254) | [v2-hook-request-fields](Agent-Hooks-Draft-V2.md#v2-hook-request-fields) 210-212 | Keyword clauses | SHOULD |
| AH-0258 | [258-259](AGENT-HOOKS-DRAFT.md#L258-L259) | [agent_startup-request](Agent-Hooks-Draft-V2.md#agent_startup-request) 612-613 | Preserved block | - |
| AH-0263 | [263-264](AGENT-HOOKS-DRAFT.md#L263-L264) | [input-request](Agent-Hooks-Draft-V2.md#input-request) 646-647 | Preserved block | - |
| AH-0268 | [268-269](AGENT-HOOKS-DRAFT.md#L268-L269) | [pre_model_call-request](Agent-Hooks-Draft-V2.md#pre_model_call-request) 680-681 | Preserved block | - |
| AH-0273 | [273-274](AGENT-HOOKS-DRAFT.md#L273-L274) | [post_model_call-request](Agent-Hooks-Draft-V2.md#post_model_call-request) 714-715 | Preserved block | - |
| AH-0276 | [276-278](AGENT-HOOKS-DRAFT.md#L276-L278) | [post_model_call-request](Agent-Hooks-Draft-V2.md#post_model_call-request) 717-719 | Keyword clauses | MAY, MUST |
| AH-0282 | [282-283](AGENT-HOOKS-DRAFT.md#L282-L283) | [pre_tool_call-request](Agent-Hooks-Draft-V2.md#pre_tool_call-request) 752-753 | Preserved block | - |
| AH-0287 | [287-288](AGENT-HOOKS-DRAFT.md#L287-L288) | [post_tool_call-request](Agent-Hooks-Draft-V2.md#post_tool_call-request) 786-787 | Preserved block | - |
| AH-0290 | [290-292](AGENT-HOOKS-DRAFT.md#L290-L292) | [post_tool_call-request](Agent-Hooks-Draft-V2.md#post_tool_call-request) 789-791 | Keyword clauses | MUST |
| AH-0296 | [296-297](AGENT-HOOKS-DRAFT.md#L296-L297) | [output-request](Agent-Hooks-Draft-V2.md#output-request) 824-825 | Preserved block | - |
| AH-0301 | [301-302](AGENT-HOOKS-DRAFT.md#L301-L302) | [agent_shutdown-request](Agent-Hooks-Draft-V2.md#agent_shutdown-request) 858-859 | Preserved block | - |
| AH-0307 | [307](AGENT-HOOKS-DRAFT.md#L307) | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) 220 | Preserved block | - |
| AH-0309 | [309](AGENT-HOOKS-DRAFT.md#L309) | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) 222 | Preserved block | - |
| AH-0311 | [311-315](AGENT-HOOKS-DRAFT.md#L311-L315) | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) 224-228 | Keyword clauses | MUST NOT |
| AH-0316 | [316-321](AGENT-HOOKS-DRAFT.md#L316-L321) | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) 229-234 | Keyword clauses | SHOULD |
| AH-0323 | [323-325](AGENT-HOOKS-DRAFT.md#L323-L325) | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) 236-238 | Preserved block | - |
| AH-0329 | [329-338](AGENT-HOOKS-DRAFT.md#L329-L338) | [v2-request-extensions](Agent-Hooks-Draft-V2.md#v2-request-extensions) 244-253 | Keyword clauses | MUST, MUST NOT |
| AH-0342 | [342](AGENT-HOOKS-DRAFT.md#L342) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 259 | Preserved block | - |
| AH-0344 | [344-348](AGENT-HOOKS-DRAFT.md#L344-L348) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 261-265 | Preserved block | - |
| AH-0350 | [350-359](AGENT-HOOKS-DRAFT.md#L350-L359) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 267-276 | Keyword clauses | MUST, MUST |
| AH-0361 | [361-367](AGENT-HOOKS-DRAFT.md#L361-L367) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 278-284 | Keyword clauses | MUST, MUST, MUST, MUST NOT |
| AH-0369 | [369](AGENT-HOOKS-DRAFT.md#L369) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 286 | Preserved block | - |
| AH-0370 | [370](AGENT-HOOKS-DRAFT.md#L370) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 287 | Table structure | - |
| AH-0371 | [371](AGENT-HOOKS-DRAFT.md#L371) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 288 | Preserved block | - |
| AH-0372 | [372](AGENT-HOOKS-DRAFT.md#L372) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 289 | Preserved block | - |
| AH-0373 | [373](AGENT-HOOKS-DRAFT.md#L373) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 290 | Preserved block | - |
| AH-0374 | [374](AGENT-HOOKS-DRAFT.md#L374) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 291 | Preserved block | - |
| AH-0375 | [375](AGENT-HOOKS-DRAFT.md#L375) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 292 | Preserved block | - |
| AH-0376 | [376](AGENT-HOOKS-DRAFT.md#L376) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 293 | Preserved block | - |
| AH-0378 | [378-385](AGENT-HOOKS-DRAFT.md#L378-L385) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 295-302 | Preserved block | - |
| AH-0387 | [387](AGENT-HOOKS-DRAFT.md#L387) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 304 | Preserved block | - |
| AH-0388 | [388](AGENT-HOOKS-DRAFT.md#L388) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 305 | Table structure | - |
| AH-0389 | [389](AGENT-HOOKS-DRAFT.md#L389) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 306 | Preserved block | - |
| AH-0390 | [390](AGENT-HOOKS-DRAFT.md#L390) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 307 | Preserved block | - |
| AH-0391 | [391](AGENT-HOOKS-DRAFT.md#L391) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 308 | Preserved block | - |
| AH-0392 | [392](AGENT-HOOKS-DRAFT.md#L392) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 309 | Preserved block | - |
| AH-0394 | [394-400](AGENT-HOOKS-DRAFT.md#L394-L400) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 311-317 | Preserved block | - |
| AH-0402 | [402-407](AGENT-HOOKS-DRAFT.md#L402-L407) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 319-324 | Keyword clauses | MUST, MUST NOT |
| AH-0409 | [409-414](AGENT-HOOKS-DRAFT.md#L409-L414) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 326-331 | Keyword clauses | MUST NOT |
| AH-0416 | [416](AGENT-HOOKS-DRAFT.md#L416) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 333 | Preserved block | - |
| AH-0418 | [418-419](AGENT-HOOKS-DRAFT.md#L418-L419) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 335-336 | Preserved block | - |
| AH-0420 | [420-421](AGENT-HOOKS-DRAFT.md#L420-L421) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 337-338 | Preserved block | - |
| AH-0422 | [422-426](AGENT-HOOKS-DRAFT.md#L422-L426) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 339-343 | Preserved block | - |
| AH-0427 | [427-428](AGENT-HOOKS-DRAFT.md#L427-L428) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 344-345 | Preserved block | - |
| AH-0429 | [429-430](AGENT-HOOKS-DRAFT.md#L429-L430) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 346-347 | Preserved block | - |
| AH-0431 | [431-432](AGENT-HOOKS-DRAFT.md#L431-L432) | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) 348-349 | Preserved block | - |
| AH-0438 | [438](AGENT-HOOKS-DRAFT.md#L438) | [v2-hooksresponse](Agent-Hooks-Draft-V2.md#v2-hooksresponse) 355 | Preserved block | - |
| AH-0440 | [440-443](AGENT-HOOKS-DRAFT.md#L440-L443) | [v2-hooksresponse](Agent-Hooks-Draft-V2.md#v2-hooksresponse) 357-360 | Keyword clauses | MUST |
| AH-0446 | [446-452](AGENT-HOOKS-DRAFT.md#L446-L452) | [v2-verdict](Agent-Hooks-Draft-V2.md#v2-verdict) 437-443 | Keyword clauses | MUST |
| AH-0456 | [456](AGENT-HOOKS-DRAFT.md#L456) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 449 | Preserved block | - |
| AH-0457 | [457](AGENT-HOOKS-DRAFT.md#L457) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 450 | Table structure | - |
| AH-0458 | [458](AGENT-HOOKS-DRAFT.md#L458) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 451 | Preserved block | - |
| AH-0459 | [459](AGENT-HOOKS-DRAFT.md#L459) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 452 | Preserved block | - |
| AH-0460 | [460](AGENT-HOOKS-DRAFT.md#L460) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 453 | Keyword clauses | MUST NOT |
| AH-0461 | [461](AGENT-HOOKS-DRAFT.md#L461) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 454 | Keyword clauses | MUST NOT |
| AH-0463 | [463-468](AGENT-HOOKS-DRAFT.md#L463-L468) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 456-461 | Keyword clauses | MUST, SHOULD |
| AH-0470 | [470-475](AGENT-HOOKS-DRAFT.md#L470-L475) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 463-468 | Preserved block | - |
| AH-0477 | [477-478](AGENT-HOOKS-DRAFT.md#L477-L478) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 470-471 | Preserved block | - |
| AH-0480 | [480-482](AGENT-HOOKS-DRAFT.md#L480-L482) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 473-475 | Fenced content | - |
| AH-0484 | [484-485](AGENT-HOOKS-DRAFT.md#L484-L485) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 477-478 | Preserved block | - |
| AH-0487 | [487-493](AGENT-HOOKS-DRAFT.md#L487-L493) | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) 480-486 | Keyword clauses | MUST |
| AH-0497 | [497-498](AGENT-HOOKS-DRAFT.md#L497-L498) | [v2-verdict-base](Agent-Hooks-Draft-V2.md#v2-verdict-base) 496-497 | Preserved block | - |
| AH-0501 | [501-502](AGENT-HOOKS-DRAFT.md#L501-L502) | [v2-allow-verdict-data](Agent-Hooks-Draft-V2.md#v2-allow-verdict-data) 503-504 | Preserved block | - |
| AH-0505 | [505-506](AGENT-HOOKS-DRAFT.md#L505-L506) | [v2-deny-verdict](Agent-Hooks-Draft-V2.md#v2-deny-verdict) 510-511 | Preserved block | - |
| AH-0509 | [509-511](AGENT-HOOKS-DRAFT.md#L509-L511) | [v2-transform-verdict](Agent-Hooks-Draft-V2.md#v2-transform-verdict) 517-519 | Keyword clauses | MUST NOT |
| AH-0513 | [513-520](AGENT-HOOKS-DRAFT.md#L513-L520) | [v2-transform-verdict](Agent-Hooks-Draft-V2.md#v2-transform-verdict) 521-528 | Keyword clauses | MUST, MUST NOT, MUST, MUST NOT |
| AH-0521 | [521-527](AGENT-HOOKS-DRAFT.md#L521-L527) | [v2-transform-verdict](Agent-Hooks-Draft-V2.md#v2-transform-verdict) 529-535 | Keyword clauses | MUST, MUST, MUST |
| AH-0528 | [528-529](AGENT-HOOKS-DRAFT.md#L528-L529) | [v2-transform-verdict](Agent-Hooks-Draft-V2.md#v2-transform-verdict) 536-537 | Preserved block | - |
| AH-0532 | [532](AGENT-HOOKS-DRAFT.md#L532) | [v2-hook-response-shapes](Agent-Hooks-Draft-V2.md#v2-hook-response-shapes) 366 | Preserved block | - |
| AH-0536 | [536-537](AGENT-HOOKS-DRAFT.md#L536-L537) | [agent_startup-response](Agent-Hooks-Draft-V2.md#agent_startup-response) 619-620 | Preserved block | - |
| AH-0541 | [541-542](AGENT-HOOKS-DRAFT.md#L541-L542) | [input-response](Agent-Hooks-Draft-V2.md#input-response) 653-654 | Preserved block | - |
| AH-0546 | [546-547](AGENT-HOOKS-DRAFT.md#L546-L547) | [pre_model_call-response](Agent-Hooks-Draft-V2.md#pre_model_call-response) 687-688 | Preserved block | - |
| AH-0551 | [551-552](AGENT-HOOKS-DRAFT.md#L551-L552) | [post_model_call-response](Agent-Hooks-Draft-V2.md#post_model_call-response) 725-726 | Preserved block | - |
| AH-0556 | [556-557](AGENT-HOOKS-DRAFT.md#L556-L557) | [pre_tool_call-response](Agent-Hooks-Draft-V2.md#pre_tool_call-response) 759-760 | Preserved block | - |
| AH-0561 | [561-562](AGENT-HOOKS-DRAFT.md#L561-L562) | [post_tool_call-response](Agent-Hooks-Draft-V2.md#post_tool_call-response) 797-798 | Preserved block | - |
| AH-0566 | [566-567](AGENT-HOOKS-DRAFT.md#L566-L567) | [output-response](Agent-Hooks-Draft-V2.md#output-response) 831-832 | Preserved block | - |
| AH-0571 | [571-572](AGENT-HOOKS-DRAFT.md#L571-L572) | [agent_shutdown-response](Agent-Hooks-Draft-V2.md#agent_shutdown-response) 865-866 | Preserved block | - |
| AH-0576 | [576-578](AGENT-HOOKS-DRAFT.md#L576-L578) | [v2-evidence](Agent-Hooks-Draft-V2.md#v2-evidence) 374-376 | Keyword clauses | MUST NOT, MUST |
| AH-0580 | [580-586](AGENT-HOOKS-DRAFT.md#L580-L586) | [v2-evidence](Agent-Hooks-Draft-V2.md#v2-evidence) 378-384 | Keyword clauses | MUST |
| AH-0590 | [590-595](AGENT-HOOKS-DRAFT.md#L590-L595) | [v2-result-labels](Agent-Hooks-Draft-V2.md#v2-result-labels) 390-395 | Keyword clauses | MUST, SHOULD, MUST NOT |
| AH-0599 | [599-600](AGENT-HOOKS-DRAFT.md#L599-L600) | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) 401-402 | Preserved block | - |
| AH-0602 | [602-607](AGENT-HOOKS-DRAFT.md#L602-L607) | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) 404-409 | Keyword clauses | MUST NOT, MUST, MUST, MUST |
| AH-0609 | [609-612](AGENT-HOOKS-DRAFT.md#L609-L612) | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) 411-414 | Keyword clauses | MUST, MUST |
| AH-0614 | [614-621](AGENT-HOOKS-DRAFT.md#L614-L621) | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) 416-423 | Keyword clauses | MUST NOT, MUST |
| AH-0623 | [623-627](AGENT-HOOKS-DRAFT.md#L623-L627) | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) 425-429 | Keyword clauses | MUST NOT, MUST NOT |
| AH-0631 | [631](AGENT-HOOKS-DRAFT.md#L631) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 882 | Preserved block | - |
| AH-0633 | [633-634](AGENT-HOOKS-DRAFT.md#L633-L634) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 884-885 | Preserved block | - |
| AH-0636 | [636](AGENT-HOOKS-DRAFT.md#L636) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 887 | Keyword clauses | MUST |
| AH-0637 | [637](AGENT-HOOKS-DRAFT.md#L637) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 888 | Table structure | - |
| AH-0638 | [638](AGENT-HOOKS-DRAFT.md#L638) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 889 | Preserved block | - |
| AH-0639 | [639](AGENT-HOOKS-DRAFT.md#L639) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 890 | Preserved block | - |
| AH-0640 | [640](AGENT-HOOKS-DRAFT.md#L640) | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) 891 | Keyword clauses | MUST NOT, MUST NOT, MUST NOT |
| AH-0644 | [644-648](AGENT-HOOKS-DRAFT.md#L644-L648) | [v2-post-action-block-semantics](Agent-Hooks-Draft-V2.md#v2-post-action-block-semantics) 897-901 | Keyword clauses | MUST NOT, MUST, MUST NOT |
| AH-0652 | [652-653](AGENT-HOOKS-DRAFT.md#L652-L653) | [v2-session-boundaries](Agent-Hooks-Draft-V2.md#v2-session-boundaries) 907-908 | Preserved block | - |
| AH-0655 | [655-659](AGENT-HOOKS-DRAFT.md#L655-L659) | [v2-session-boundaries](Agent-Hooks-Draft-V2.md#v2-session-boundaries) 910-914 | Keyword clauses | MUST NOT, MUST |
| AH-0660 | [660-664](AGENT-HOOKS-DRAFT.md#L660-L664) | [v2-session-boundaries](Agent-Hooks-Draft-V2.md#v2-session-boundaries) 915-919 | Keyword clauses | MUST NOT, MUST NOT |
| AH-0668 | [668-671](AGENT-HOOKS-DRAFT.md#L668-L671) | [v2-block-propagation](Agent-Hooks-Draft-V2.md#v2-block-propagation) 925-928 | Keyword clauses | MUST NOT, MUST |
| AH-0675 | [675-679](AGENT-HOOKS-DRAFT.md#L675-L679) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 934-938 | Keyword clauses | MUST |
| AH-0681 | [681](AGENT-HOOKS-DRAFT.md#L681) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 940 | Preserved block | - |
| AH-0682 | [682](AGENT-HOOKS-DRAFT.md#L682) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 941 | Table structure | - |
| AH-0683 | [683](AGENT-HOOKS-DRAFT.md#L683) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 942 | Preserved block | - |
| AH-0684 | [684](AGENT-HOOKS-DRAFT.md#L684) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 943 | Preserved block | - |
| AH-0685 | [685](AGENT-HOOKS-DRAFT.md#L685) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 944 | Preserved block | - |
| AH-0687 | [687-695](AGENT-HOOKS-DRAFT.md#L687-L695) | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) 946-954 | Keyword clauses | MUST NOT |
| AH-0699 | [699-707](AGENT-HOOKS-DRAFT.md#L699-L707) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 960-968 | Keyword clauses | MUST NOT, MUST |
| AH-0709 | [709-712](AGENT-HOOKS-DRAFT.md#L709-L712) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 970-973 | Preserved block | - |
| AH-0714 | [714-715](AGENT-HOOKS-DRAFT.md#L714-L715) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 975-976 | Preserved block | - |
| AH-0716 | [716-718](AGENT-HOOKS-DRAFT.md#L716-L718) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 977-979 | Preserved block | - |
| AH-0719 | [719-721](AGENT-HOOKS-DRAFT.md#L719-L721) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 980-982 | Preserved block | - |
| AH-0722 | [722-723](AGENT-HOOKS-DRAFT.md#L722-L723) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 983-984 | Preserved block | - |
| AH-0724 | [724](AGENT-HOOKS-DRAFT.md#L724) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 985 | Preserved block | - |
| AH-0725 | [725](AGENT-HOOKS-DRAFT.md#L725) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 986 | Preserved block | - |
| AH-0727 | [727-730](AGENT-HOOKS-DRAFT.md#L727-L730) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 988-991 | Preserved block | - |
| AH-0732 | [732-734](AGENT-HOOKS-DRAFT.md#L732-L734) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 993-995 | Keyword clauses | MUST |
| AH-0736 | [736-746](AGENT-HOOKS-DRAFT.md#L736-L746) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 997-1007 | Fenced content | - |
| AH-0748 | [748-755](AGENT-HOOKS-DRAFT.md#L748-L755) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1009-1016 | Preserved block | - |
| AH-0757 | [757-760](AGENT-HOOKS-DRAFT.md#L757-L760) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1018-1021 | Preserved block | - |
| AH-0761 | [761-762](AGENT-HOOKS-DRAFT.md#L761-L762) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1022-1023 | Preserved block | - |
| AH-0763 | [763-764](AGENT-HOOKS-DRAFT.md#L763-L764) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1024-1025 | Preserved block | - |
| AH-0765 | [765](AGENT-HOOKS-DRAFT.md#L765) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1026 | Preserved block | - |
| AH-0766 | [766-770](AGENT-HOOKS-DRAFT.md#L766-L770) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1027-1031 | Preserved block | - |
| AH-0771 | [771-774](AGENT-HOOKS-DRAFT.md#L771-L774) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1032-1035 | Keyword clauses | REQUIRED |
| AH-0776 | [776-779](AGENT-HOOKS-DRAFT.md#L776-L779) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1037-1040 | Preserved block | - |
| AH-0781 | [781-792](AGENT-HOOKS-DRAFT.md#L781-L792) | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) 1042-1053 | Keyword clauses | MUST, MUST, MUST |
| AH-0798 | [798](AGENT-HOOKS-DRAFT.md#L798) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1059 | Preserved block | - |
| AH-0800 | [800-803](AGENT-HOOKS-DRAFT.md#L800-L803) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1061-1064 | Keyword clauses | MUST |
| AH-0805 | [805-806](AGENT-HOOKS-DRAFT.md#L805-L806) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1066-1067 | Keyword clauses | MUST NOT |
| AH-0807 | [807-809](AGENT-HOOKS-DRAFT.md#L807-L809) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1068-1070 | Keyword clauses | MUST, MUST NOT |
| AH-0810 | [810-813](AGENT-HOOKS-DRAFT.md#L810-L813) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1071-1074 | Keyword clauses | MUST |
| AH-0814 | [814-815](AGENT-HOOKS-DRAFT.md#L814-L815) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1075-1076 | Keyword clauses | SHOULD, RECOMMENDED |
| AH-0817 | [817-823](AGENT-HOOKS-DRAFT.md#L817-L823) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1078-1084 | Preserved block | - |
| AH-0825 | [825-832](AGENT-HOOKS-DRAFT.md#L825-L832) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1086-1093 | Keyword clauses | MAY |
| AH-0834 | [834-837](AGENT-HOOKS-DRAFT.md#L834-L837) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1095-1098 | Keyword clauses | MUST |
| AH-0838 | [838-840](AGENT-HOOKS-DRAFT.md#L838-L840) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1099-1101 | Keyword clauses | MUST |
| AH-0841 | [841-843](AGENT-HOOKS-DRAFT.md#L841-L843) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1102-1104 | Preserved block | - |
| AH-0845 | [845-854](AGENT-HOOKS-DRAFT.md#L845-L854) | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) 1106-1115 | Keyword clauses | MUST NOT, MUST NOT |
| AH-0858 | [858-864](AGENT-HOOKS-DRAFT.md#L858-L864) | [v2-composition-is-host-configuration](Agent-Hooks-Draft-V2.md#v2-composition-is-host-configuration) 1121-1127 | Keyword clauses | MUST |
| AH-0868 | [868-872](AGENT-HOOKS-DRAFT.md#L868-L872) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1133-1137 | Keyword clauses | MUST NOT, MAY |
| AH-0874 | [874](AGENT-HOOKS-DRAFT.md#L874) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1139 | Preserved block | - |
| AH-0875 | [875](AGENT-HOOKS-DRAFT.md#L875) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1140 | Table structure | - |
| AH-0876 | [876](AGENT-HOOKS-DRAFT.md#L876) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1141 | Preserved block | - |
| AH-0877 | [877](AGENT-HOOKS-DRAFT.md#L877) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1142 | Preserved block | - |
| AH-0878 | [878](AGENT-HOOKS-DRAFT.md#L878) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1143 | Preserved block | - |
| AH-0879 | [879](AGENT-HOOKS-DRAFT.md#L879) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1144 | Preserved block | - |
| AH-0881 | [881-882](AGENT-HOOKS-DRAFT.md#L881-L882) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1146-1147 | Preserved block | - |
| AH-0884 | [884-890](AGENT-HOOKS-DRAFT.md#L884-L890) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1149-1155 | Preserved block | - |
| AH-0892 | [892-897](AGENT-HOOKS-DRAFT.md#L892-L897) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1157-1162 | Keyword clauses | MAY |
| AH-0899 | [899-900](AGENT-HOOKS-DRAFT.md#L899-L900) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1164-1165 | Keyword clauses | MUST NOT |
| AH-0902 | [902-903](AGENT-HOOKS-DRAFT.md#L902-L903) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1167-1168 | Preserved block | - |
| AH-0904 | [904-906](AGENT-HOOKS-DRAFT.md#L904-L906) | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) 1169-1171 | Preserved block | - |
| AH-0910 | [910](AGENT-HOOKS-DRAFT.md#L910) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1177 | Preserved block | - |
| AH-0912 | [912-918](AGENT-HOOKS-DRAFT.md#L912-L918) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1179-1185 | Preserved block | - |
| AH-0919 | [919-920](AGENT-HOOKS-DRAFT.md#L919-L920) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1186-1187 | Preserved block | - |
| AH-0921 | [921-929](AGENT-HOOKS-DRAFT.md#L921-L929) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1188-1196 | Preserved block | - |
| AH-0930 | [930-933](AGENT-HOOKS-DRAFT.md#L930-L933) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1197-1200 | Preserved block | - |
| AH-0934 | [934-935](AGENT-HOOKS-DRAFT.md#L934-L935) | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) 1201-1202 | Preserved block | - |
| AH-0939 | [939-950](AGENT-HOOKS-DRAFT.md#L939-L950) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1208-1219 | Keyword clauses | MUST |
| AH-0952 | [952-955](AGENT-HOOKS-DRAFT.md#L952-L955) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1221-1224 | Preserved block | - |
| AH-0957 | [957-962](AGENT-HOOKS-DRAFT.md#L957-L962) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1226-1231 | Keyword clauses | MUST |
| AH-0963 | [963-971](AGENT-HOOKS-DRAFT.md#L963-L971) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1232-1240 | Keyword clauses | MUST |
| AH-0973 | [973-974](AGENT-HOOKS-DRAFT.md#L973-L974) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1242-1243 | Preserved block | - |
| AH-0976 | [976-977](AGENT-HOOKS-DRAFT.md#L976-L977) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1245-1246 | Preserved block | - |
| AH-0979 | [979-982](AGENT-HOOKS-DRAFT.md#L979-L982) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1248-1251 | Preserved block | - |
| AH-0984 | [984-986](AGENT-HOOKS-DRAFT.md#L984-L986) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1253-1255 | Preserved block | - |
| AH-0987 | [987-990](AGENT-HOOKS-DRAFT.md#L987-L990) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1256-1259 | Preserved block | - |
| AH-0992 | [992-999](AGENT-HOOKS-DRAFT.md#L992-L999) | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) 1261-1268 | Preserved block | - |
| AH-1003 | [1003-1004](AGENT-HOOKS-DRAFT.md#L1003-L1004) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1274-1275 | Preserved block | - |
| AH-1006 | [1006-1007](AGENT-HOOKS-DRAFT.md#L1006-L1007) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1277-1278 | Preserved block | - |
| AH-1009 | [1009-1010](AGENT-HOOKS-DRAFT.md#L1009-L1010) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1280-1281 | Preserved block | - |
| AH-1011 | [1011-1014](AGENT-HOOKS-DRAFT.md#L1011-L1014) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1282-1285 | Preserved block | - |
| AH-1015 | [1015-1016](AGENT-HOOKS-DRAFT.md#L1015-L1016) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1286-1287 | Preserved block | - |
| AH-1017 | [1017-1020](AGENT-HOOKS-DRAFT.md#L1017-L1020) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1288-1291 | Keyword clauses | MAY |
| AH-1022 | [1022-1026](AGENT-HOOKS-DRAFT.md#L1022-L1026) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1293-1297 | Preserved block | - |
| AH-1028 | [1028-1031](AGENT-HOOKS-DRAFT.md#L1028-L1031) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1299-1302 | Preserved block | - |
| AH-1033 | [1033-1034](AGENT-HOOKS-DRAFT.md#L1033-L1034) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1304-1305 | Preserved block | - |
| AH-1035 | [1035-1038](AGENT-HOOKS-DRAFT.md#L1035-L1038) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1306-1309 | Preserved block | - |
| AH-1040 | [1040-1041](AGENT-HOOKS-DRAFT.md#L1040-L1041) | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) 1311-1312 | Preserved block | - |
| AH-1045 | [1045-1053](AGENT-HOOKS-DRAFT.md#L1045-L1053) | [v2-approval-substitution](Agent-Hooks-Draft-V2.md#v2-approval-substitution) 1318-1326 | Preserved block | - |
| AH-1057 | [1057](AGENT-HOOKS-DRAFT.md#L1057) | [v2-host-declaration-document](Agent-Hooks-Draft-V2.md#v2-host-declaration-document) 1332 | Preserved block | - |
| AH-1061 | [1061-1070](AGENT-HOOKS-DRAFT.md#L1061-L1070) | [v2-purpose-and-scope](Agent-Hooks-Draft-V2.md#v2-purpose-and-scope) 1338-1347 | Keyword clauses | MAY, MUST NOT |
| AH-1072 | [1072-1073](AGENT-HOOKS-DRAFT.md#L1072-L1073) | [v2-purpose-and-scope](Agent-Hooks-Draft-V2.md#v2-purpose-and-scope) 1349-1350 | Preserved block | - |
| AH-1077 | [1077-1080](AGENT-HOOKS-DRAFT.md#L1077-L1080) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1356-1359 | Preserved block | - |
| AH-1082 | [1082-1083](AGENT-HOOKS-DRAFT.md#L1082-L1083) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1361-1362 | Preserved block | - |
| AH-1085 | [1085](AGENT-HOOKS-DRAFT.md#L1085) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1364 | Preserved block | - |
| AH-1087 | [1087-1099](AGENT-HOOKS-DRAFT.md#L1087-L1099) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1366-1378 | Keyword clauses | MAY |
| AH-1101 | [1101-1103](AGENT-HOOKS-DRAFT.md#L1101-L1103) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1380-1382 | Keyword clauses | MUST |
| AH-1105 | [1105-1119](AGENT-HOOKS-DRAFT.md#L1105-L1119) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1384-1398 | Preserved block | - |
| AH-1121 | [1121-1127](AGENT-HOOKS-DRAFT.md#L1121-L1127) | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) 1400-1406 | Preserved block | - |
| AH-1131 | [1131-1132](AGENT-HOOKS-DRAFT.md#L1131-L1132) | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) 1412-1413 | Preserved block | - |
| AH-1134 | [1134](AGENT-HOOKS-DRAFT.md#L1134) | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) 1415 | Preserved block | - |
| AH-1136 | [1136-1144](AGENT-HOOKS-DRAFT.md#L1136-L1144) | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) 1417-1425 | Keyword clauses | MUST, MUST, MUST |
| AH-1146 | [1146-1156](AGENT-HOOKS-DRAFT.md#L1146-L1156) | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) 1427-1437 | Keyword clauses | MUST, MUST, MUST, MUST |
| AH-1158 | [1158-1162](AGENT-HOOKS-DRAFT.md#L1158-L1162) | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) 1439-1443 | Preserved block | - |
| AH-1166 | [1166-1167](AGENT-HOOKS-DRAFT.md#L1166-L1167) | [v2-bindings](Agent-Hooks-Draft-V2.md#v2-bindings) 1449-1450 | Preserved block | - |
| AH-1169 | [1169-1177](AGENT-HOOKS-DRAFT.md#L1169-L1177) | [v2-bindings](Agent-Hooks-Draft-V2.md#v2-bindings) 1452-1460 | Keyword clauses | MAY |
| AH-1179 | [1179-1195](AGENT-HOOKS-DRAFT.md#L1179-L1195) | [v2-bindings](Agent-Hooks-Draft-V2.md#v2-bindings) 1462-1478 | Keyword clauses | MUST, MUST NOT, SHOULD, MUST NOT |
| AH-1197 | [1197-1204](AGENT-HOOKS-DRAFT.md#L1197-L1204) | [v2-bindings](Agent-Hooks-Draft-V2.md#v2-bindings) 1480-1487 | Keyword clauses | REQUIRED |
| AH-1208 | [1208-1209](AGENT-HOOKS-DRAFT.md#L1208-L1209) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1493-1494 | Preserved block | - |
| AH-1211 | [1211](AGENT-HOOKS-DRAFT.md#L1211) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1496 | Preserved block | - |
| AH-1212 | [1212](AGENT-HOOKS-DRAFT.md#L1212) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1497 | Table structure | - |
| AH-1213 | [1213](AGENT-HOOKS-DRAFT.md#L1213) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1498 | Preserved block | - |
| AH-1214 | [1214](AGENT-HOOKS-DRAFT.md#L1214) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1499 | Preserved block | - |
| AH-1215 | [1215](AGENT-HOOKS-DRAFT.md#L1215) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1500 | Preserved block | - |
| AH-1216 | [1216](AGENT-HOOKS-DRAFT.md#L1216) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1501 | Preserved block | - |
| AH-1217 | [1217](AGENT-HOOKS-DRAFT.md#L1217) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1502 | Preserved block | - |
| AH-1218 | [1218](AGENT-HOOKS-DRAFT.md#L1218) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1503 | Preserved block | - |
| AH-1219 | [1219](AGENT-HOOKS-DRAFT.md#L1219) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1504 | Preserved block | - |
| AH-1220 | [1220](AGENT-HOOKS-DRAFT.md#L1220) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1505 | Preserved block | - |
| AH-1221 | [1221](AGENT-HOOKS-DRAFT.md#L1221) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1506 | Preserved block | - |
| AH-1222 | [1222](AGENT-HOOKS-DRAFT.md#L1222) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1507 | Preserved block | - |
| AH-1224 | [1224-1230](AGENT-HOOKS-DRAFT.md#L1224-L1230) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1509-1515 | Preserved block | - |
| AH-1232 | [1232-1237](AGENT-HOOKS-DRAFT.md#L1232-L1237) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1517-1522 | Keyword clauses | MUST NOT |
| AH-1239 | [1239](AGENT-HOOKS-DRAFT.md#L1239) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1524 | Preserved block | - |
| AH-1240 | [1240](AGENT-HOOKS-DRAFT.md#L1240) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1525 | Table structure | - |
| AH-1241 | [1241](AGENT-HOOKS-DRAFT.md#L1241) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1526 | Preserved block | - |
| AH-1242 | [1242](AGENT-HOOKS-DRAFT.md#L1242) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1527 | Preserved block | - |
| AH-1243 | [1243](AGENT-HOOKS-DRAFT.md#L1243) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1528 | Preserved block | - |
| AH-1244 | [1244](AGENT-HOOKS-DRAFT.md#L1244) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1529 | Preserved block | - |
| AH-1245 | [1245](AGENT-HOOKS-DRAFT.md#L1245) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1530 | Preserved block | - |
| AH-1246 | [1246](AGENT-HOOKS-DRAFT.md#L1246) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1531 | Preserved block | - |
| AH-1247 | [1247](AGENT-HOOKS-DRAFT.md#L1247) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1532 | Preserved block | - |
| AH-1248 | [1248](AGENT-HOOKS-DRAFT.md#L1248) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1533 | Preserved block | - |
| AH-1249 | [1249](AGENT-HOOKS-DRAFT.md#L1249) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1534 | Preserved block | - |
| AH-1250 | [1250](AGENT-HOOKS-DRAFT.md#L1250) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1535 | Preserved block | - |
| AH-1252 | [1252-1259](AGENT-HOOKS-DRAFT.md#L1252-L1259) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1537-1544 | Keyword clauses | MUST NOT, MUST, MUST, MUST NOT |
| AH-1261 | [1261-1264](AGENT-HOOKS-DRAFT.md#L1261-L1264) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1546-1549 | Preserved block | - |
| AH-1266 | [1266-1268](AGENT-HOOKS-DRAFT.md#L1266-L1268) | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) 1551-1553 | Preserved block | - |
| AH-1272 | [1272-1274](AGENT-HOOKS-DRAFT.md#L1272-L1274) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1559-1561 | Preserved block | - |
| AH-1276 | [1276](AGENT-HOOKS-DRAFT.md#L1276) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1563 | Preserved block | - |
| AH-1277 | [1277](AGENT-HOOKS-DRAFT.md#L1277) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1564 | Preserved block | - |
| AH-1278 | [1278-1281](AGENT-HOOKS-DRAFT.md#L1278-L1281) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1565-1568 | Preserved block | - |
| AH-1283 | [1283-1285](AGENT-HOOKS-DRAFT.md#L1283-L1285) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1570-1572 | Keyword clauses | MUST |
| AH-1287 | [1287-1291](AGENT-HOOKS-DRAFT.md#L1287-L1291) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1574-1578 | Keyword clauses | MUST |
| AH-1293 | [1293-1295](AGENT-HOOKS-DRAFT.md#L1293-L1295) | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) 1580-1582 | Preserved block | - |
| AH-1299 | [1299-1308](AGENT-HOOKS-DRAFT.md#L1299-L1308) | [v2-records](Agent-Hooks-Draft-V2.md#v2-records) 1588-1597 | Preserved block | - |
| AH-1310 | [1310-1314](AGENT-HOOKS-DRAFT.md#L1310-L1314) | [v2-records](Agent-Hooks-Draft-V2.md#v2-records) 1599-1603 | Preserved block | - |
| AH-1316 | [1316-1318](AGENT-HOOKS-DRAFT.md#L1316-L1318) | [v2-records](Agent-Hooks-Draft-V2.md#v2-records) 1605-1607 | Keyword clauses | SHOULD |
| AH-1322 | [1322-1329](AGENT-HOOKS-DRAFT.md#L1322-L1329) | [v2-declaration-conformance](Agent-Hooks-Draft-V2.md#v2-declaration-conformance) 1613-1620 | Keyword clauses | MUST, MUST |
| AH-1331 | [1331-1335](AGENT-HOOKS-DRAFT.md#L1331-L1335) | [v2-declaration-conformance](Agent-Hooks-Draft-V2.md#v2-declaration-conformance) 1622-1626 | Keyword clauses | MAY |
| AH-1341 | [1341](AGENT-HOOKS-DRAFT.md#L1341) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1632 | Preserved block | - |
| AH-1343 | [1343](AGENT-HOOKS-DRAFT.md#L1343) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1634 | Keyword clauses | MUST |
| AH-1345 | [1345](AGENT-HOOKS-DRAFT.md#L1345) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1636 | Preserved block | - |
| AH-1346 | [1346](AGENT-HOOKS-DRAFT.md#L1346) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1637 | Table structure | - |
| AH-1347 | [1347](AGENT-HOOKS-DRAFT.md#L1347) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1638 | Preserved block | - |
| AH-1348 | [1348](AGENT-HOOKS-DRAFT.md#L1348) | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) 1639 | Keyword clauses | MUST, MUST NOT, MUST NOT, MUST NOT |
| AH-1354 | [1354](AGENT-HOOKS-DRAFT.md#L1354) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1645 | Preserved block | - |
| AH-1356 | [1356-1359](AGENT-HOOKS-DRAFT.md#L1356-L1359) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1647-1650 | Preserved block | - |
| AH-1361 | [1361-1362](AGENT-HOOKS-DRAFT.md#L1361-L1362) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1652-1653 | Preserved block | - |
| AH-1364 | [1364-1367](AGENT-HOOKS-DRAFT.md#L1364-L1367) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1655-1658 | Preserved block | - |
| AH-1369 | [1369](AGENT-HOOKS-DRAFT.md#L1369) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1660 | Preserved block | - |
| AH-1370 | [1370](AGENT-HOOKS-DRAFT.md#L1370) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1661 | Preserved block | - |
| AH-1371 | [1371-1372](AGENT-HOOKS-DRAFT.md#L1371-L1372) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1662-1663 | Keyword clauses | MUST |
| AH-1373 | [1373-1377](AGENT-HOOKS-DRAFT.md#L1373-L1377) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1664-1668 | Keyword clauses | MUST, MUST |
| AH-1378 | [1378-1380](AGENT-HOOKS-DRAFT.md#L1378-L1380) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1669-1671 | Preserved block | - |
| AH-1381 | [1381-1382](AGENT-HOOKS-DRAFT.md#L1381-L1382) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1672-1673 | Keyword clauses | MUST |
| AH-1383 | [1383-1384](AGENT-HOOKS-DRAFT.md#L1383-L1384) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1674-1675 | Keyword clauses | MUST |
| AH-1385 | [1385](AGENT-HOOKS-DRAFT.md#L1385) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1676 | Preserved block | - |
| AH-1386 | [1386-1388](AGENT-HOOKS-DRAFT.md#L1386-L1388) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1677-1679 | Preserved block | - |
| AH-1389 | [1389-1391](AGENT-HOOKS-DRAFT.md#L1389-L1391) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1680-1682 | Preserved block | - |
| AH-1392 | [1392-1393](AGENT-HOOKS-DRAFT.md#L1392-L1393) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1683-1684 | Preserved block | - |
| AH-1395 | [1395-1399](AGENT-HOOKS-DRAFT.md#L1395-L1399) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1686-1690 | Preserved block | - |
| AH-1401 | [1401-1408](AGENT-HOOKS-DRAFT.md#L1401-L1408) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1692-1699 | Preserved block | - |
| AH-1410 | [1410-1414](AGENT-HOOKS-DRAFT.md#L1410-L1414) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1701-1705 | Keyword clauses | MAY |
| AH-1416 | [1416-1418](AGENT-HOOKS-DRAFT.md#L1416-L1418) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1707-1709 | Preserved block | - |
| AH-1419 | [1419-1420](AGENT-HOOKS-DRAFT.md#L1419-L1420) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1710-1711 | Preserved block | - |
| AH-1421 | [1421-1422](AGENT-HOOKS-DRAFT.md#L1421-L1422) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1712-1713 | Preserved block | - |
| AH-1423 | [1423-1425](AGENT-HOOKS-DRAFT.md#L1423-L1425) | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) 1714-1716 | Keyword clauses | SHOULD |
| AH-1431 | [1431](AGENT-HOOKS-DRAFT.md#L1431) | [v2-context-identity-and-the-interception-record](Agent-Hooks-Draft-V2.md#v2-context-identity-and-the-interception-record) 1722 | Preserved block | - |
| AH-1435 | [1435-1438](AGENT-HOOKS-DRAFT.md#L1435-L1438) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1728-1731 | Preserved block | - |
| AH-1440 | [1440-1441](AGENT-HOOKS-DRAFT.md#L1440-L1441) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1733-1734 | Preserved block | - |
| AH-1442 | [1442-1443](AGENT-HOOKS-DRAFT.md#L1442-L1443) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1735-1736 | Preserved block | - |
| AH-1445 | [1445](AGENT-HOOKS-DRAFT.md#L1445) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1738 | Preserved block | - |
| AH-1447 | [1447](AGENT-HOOKS-DRAFT.md#L1447) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1740 | Preserved block | - |
| AH-1448 | [1448](AGENT-HOOKS-DRAFT.md#L1448) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1741 | Table structure | - |
| AH-1449 | [1449](AGENT-HOOKS-DRAFT.md#L1449) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1742 | Preserved block | - |
| AH-1450 | [1450](AGENT-HOOKS-DRAFT.md#L1450) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1743 | Preserved block | - |
| AH-1452 | [1452-1455](AGENT-HOOKS-DRAFT.md#L1452-L1455) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1745-1748 | Keyword clauses | SHOULD, RECOMMENDED |
| AH-1456 | [1456](AGENT-HOOKS-DRAFT.md#L1456) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1749 | Keyword clauses | MUST |
| AH-1458 | [1458-1462](AGENT-HOOKS-DRAFT.md#L1458-L1462) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1751-1755 | Keyword clauses | MUST |
| AH-1464 | [1464-1469](AGENT-HOOKS-DRAFT.md#L1464-L1469) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1757-1762 | Keyword clauses | MUST, MUST NOT |
| AH-1471 | [1471-1474](AGENT-HOOKS-DRAFT.md#L1471-L1474) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1764-1767 | Keyword clauses | SHOULD, MUST |
| AH-1476 | [1476-1478](AGENT-HOOKS-DRAFT.md#L1476-L1478) | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) 1769-1771 | Preserved block | - |
| AH-1482 | [1482-1483](AGENT-HOOKS-DRAFT.md#L1482-L1483) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1777-1778 | Preserved block | - |
| AH-1485 | [1485-1490](AGENT-HOOKS-DRAFT.md#L1485-L1490) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1780-1785 | Preserved block | - |
| AH-1491 | [1491-1501](AGENT-HOOKS-DRAFT.md#L1491-L1501) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1786-1796 | Preserved block | - |
| AH-1503 | [1503-1508](AGENT-HOOKS-DRAFT.md#L1503-L1508) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1798-1803 | Keyword clauses | MUST |
| AH-1510 | [1510-1511](AGENT-HOOKS-DRAFT.md#L1510-L1511) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1805-1806 | Preserved block | - |
| AH-1512 | [1512-1514](AGENT-HOOKS-DRAFT.md#L1512-L1514) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1807-1809 | Preserved block | - |
| AH-1516 | [1516](AGENT-HOOKS-DRAFT.md#L1516) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1811 | Preserved block | - |
| AH-1518 | [1518-1527](AGENT-HOOKS-DRAFT.md#L1518-L1527) | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) 1813-1822 | Keyword clauses | MUST, MUST |
| AH-1531 | [1531-1534](AGENT-HOOKS-DRAFT.md#L1531-L1534) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1828-1831 | Keyword clauses | MUST, MUST |
| AH-1536 | [1536-1537](AGENT-HOOKS-DRAFT.md#L1536-L1537) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1833-1834 | Preserved block | - |
| AH-1538 | [1538-1540](AGENT-HOOKS-DRAFT.md#L1538-L1540) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1835-1837 | Preserved block | - |
| AH-1541 | [1541-1542](AGENT-HOOKS-DRAFT.md#L1541-L1542) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1838-1839 | Preserved block | - |
| AH-1543 | [1543-1545](AGENT-HOOKS-DRAFT.md#L1543-L1545) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1840-1842 | Preserved block | - |
| AH-1546 | [1546-1548](AGENT-HOOKS-DRAFT.md#L1546-L1548) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1843-1845 | Preserved block | - |
| AH-1549 | [1549-1551](AGENT-HOOKS-DRAFT.md#L1549-L1551) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1846-1848 | Preserved block | - |
| AH-1553 | [1553-1559](AGENT-HOOKS-DRAFT.md#L1553-L1559) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1850-1856 | Keyword clauses | MUST NOT |
| AH-1561 | [1561-1562](AGENT-HOOKS-DRAFT.md#L1561-L1562) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1858-1859 | Preserved block | - |
| AH-1564 | [1564-1566](AGENT-HOOKS-DRAFT.md#L1564-L1566) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1861-1863 | Preserved block | - |
| AH-1568 | [1568-1577](AGENT-HOOKS-DRAFT.md#L1568-L1577) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1865-1874 | Preserved block | - |
| AH-1579 | [1579-1587](AGENT-HOOKS-DRAFT.md#L1579-L1587) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1876-1884 | Keyword clauses | MUST, MUST, MUST |
| AH-1589 | [1589-1612](AGENT-HOOKS-DRAFT.md#L1589-L1612) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1886-1909 | Keyword clauses | MUST, SHOULD, OPTIONAL |
| AH-1614 | [1614-1620](AGENT-HOOKS-DRAFT.md#L1614-L1620) | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) 1911-1917 | Keyword clauses | SHOULD |
| AH-1626 | [1626](AGENT-HOOKS-DRAFT.md#L1626) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1923 | Preserved block | - |
| AH-1628 | [1628-1631](AGENT-HOOKS-DRAFT.md#L1628-L1631) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1925-1928 | Keyword clauses | MUST, MUST NOT |
| AH-1633 | [1633](AGENT-HOOKS-DRAFT.md#L1633) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1930 | Preserved block | - |
| AH-1634 | [1634](AGENT-HOOKS-DRAFT.md#L1634) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1931 | Table structure | - |
| AH-1635 | [1635](AGENT-HOOKS-DRAFT.md#L1635) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1932 | Preserved block | - |
| AH-1636 | [1636](AGENT-HOOKS-DRAFT.md#L1636) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1933 | Preserved block | - |
| AH-1637 | [1637](AGENT-HOOKS-DRAFT.md#L1637) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1934 | Preserved block | - |
| AH-1638 | [1638](AGENT-HOOKS-DRAFT.md#L1638) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1935 | Preserved block | - |
| AH-1639 | [1639](AGENT-HOOKS-DRAFT.md#L1639) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1936 | Preserved block | - |
| AH-1640 | [1640](AGENT-HOOKS-DRAFT.md#L1640) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1937 | Preserved block | - |
| AH-1641 | [1641](AGENT-HOOKS-DRAFT.md#L1641) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1938 | Preserved block | - |
| AH-1642 | [1642](AGENT-HOOKS-DRAFT.md#L1642) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1939 | Preserved block | - |
| AH-1643 | [1643](AGENT-HOOKS-DRAFT.md#L1643) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1940 | Preserved block | - |
| AH-1644 | [1644](AGENT-HOOKS-DRAFT.md#L1644) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1941 | Preserved block | - |
| AH-1645 | [1645](AGENT-HOOKS-DRAFT.md#L1645) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1942 | Preserved block | - |
| AH-1646 | [1646](AGENT-HOOKS-DRAFT.md#L1646) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1943 | Preserved block | - |
| AH-1647 | [1647](AGENT-HOOKS-DRAFT.md#L1647) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1944 | Preserved block | - |
| AH-1649 | [1649-1652](AGENT-HOOKS-DRAFT.md#L1649-L1652) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1946-1949 | Preserved block | - |
| AH-1654 | [1654-1655](AGENT-HOOKS-DRAFT.md#L1654-L1655) | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) 1951-1952 | Preserved block | - |
| AH-1659 | [1659-1663](AGENT-HOOKS-DRAFT.md#L1659-L1663) | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) 1958-1962 | Keyword clauses | MUST, MUST NOT |
| AH-1665 | [1665](AGENT-HOOKS-DRAFT.md#L1665) | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) 1964 | Preserved block | - |
| AH-1666 | [1666](AGENT-HOOKS-DRAFT.md#L1666) | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) 1965 | Table structure | - |
| AH-1667 | [1667](AGENT-HOOKS-DRAFT.md#L1667) | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) 1966 | Preserved block | - |
| AH-1669 | [1669-1670](AGENT-HOOKS-DRAFT.md#L1669-L1670) | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) 1968-1969 | Preserved block | - |
| AH-1676 | [1676](AGENT-HOOKS-DRAFT.md#L1676) | [v2-streaming-and-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-streaming-and-parallel-tool-calls) 1975 | Preserved block | - |
| AH-1680 | [1680-1684](AGENT-HOOKS-DRAFT.md#L1680-L1684) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 1981-1985 | Keyword clauses | MUST, MUST, MUST NOT |
| AH-1686 | [1686-1692](AGENT-HOOKS-DRAFT.md#L1686-L1692) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 1987-1993 | Preserved block | - |
| AH-1694 | [1694-1698](AGENT-HOOKS-DRAFT.md#L1694-L1698) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 1995-1999 | Keyword clauses | MAY |
| AH-1700 | [1700-1701](AGENT-HOOKS-DRAFT.md#L1700-L1701) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2001-2002 | Preserved block | - |
| AH-1702 | [1702-1703](AGENT-HOOKS-DRAFT.md#L1702-L1703) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2003-2004 | Preserved block | - |
| AH-1704 | [1704-1706](AGENT-HOOKS-DRAFT.md#L1704-L1706) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2005-2007 | Keyword clauses | MUST |
| AH-1707 | [1707-1710](AGENT-HOOKS-DRAFT.md#L1707-L1710) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2008-2011 | Keyword clauses | MUST NOT |
| AH-1712 | [1712-1714](AGENT-HOOKS-DRAFT.md#L1712-L1714) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2013-2015 | Preserved block | - |
| AH-1716 | [1716-1727](AGENT-HOOKS-DRAFT.md#L1716-L1727) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2017-2028 | Preserved block | - |
| AH-1729 | [1729-1741](AGENT-HOOKS-DRAFT.md#L1729-L1741) | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) 2030-2042 | Preserved block | - |
| AH-1745 | [1745-1748](AGENT-HOOKS-DRAFT.md#L1745-L1748) | [v2-streaming-to-the-caller](Agent-Hooks-Draft-V2.md#v2-streaming-to-the-caller) 2048-2051 | Keyword clauses | MUST, MUST NOT |
| AH-1750 | [1750-1756](AGENT-HOOKS-DRAFT.md#L1750-L1756) | [v2-streaming-to-the-caller](Agent-Hooks-Draft-V2.md#v2-streaming-to-the-caller) 2053-2059 | Keyword clauses | MUST, MUST NOT |
| AH-1758 | [1758-1763](AGENT-HOOKS-DRAFT.md#L1758-L1763) | [v2-streaming-to-the-caller](Agent-Hooks-Draft-V2.md#v2-streaming-to-the-caller) 2061-2066 | Preserved block | - |
| AH-1765 | [1765-1769](AGENT-HOOKS-DRAFT.md#L1765-L1769) | [v2-streaming-to-the-caller](Agent-Hooks-Draft-V2.md#v2-streaming-to-the-caller) 2068-2072 | Keyword clauses | MUST |
| AH-1773 | [1773-1774](AGENT-HOOKS-DRAFT.md#L1773-L1774) | [v2-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-parallel-tool-calls) 2078-2079 | Keyword clauses | MAY |
| AH-1776 | [1776-1780](AGENT-HOOKS-DRAFT.md#L1776-L1780) | [v2-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-parallel-tool-calls) 2081-2085 | Keyword clauses | MUST, MUST NOT, MUST NOT |
| AH-1781 | [1781-1787](AGENT-HOOKS-DRAFT.md#L1781-L1787) | [v2-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-parallel-tool-calls) 2086-2092 | Keyword clauses | MAY, MAY |
| AH-1791 | [1791](AGENT-HOOKS-DRAFT.md#L1791) | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) 2098 | Preserved block | - |
| AH-1793 | [1793-1796](AGENT-HOOKS-DRAFT.md#L1793-L1796) | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) 2100-2103 | Keyword clauses | SHOULD |
| AH-1798 | [1798](AGENT-HOOKS-DRAFT.md#L1798) | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) 2105 | Keyword clauses | RECOMMENDED |
| AH-1799 | [1799-1803](AGENT-HOOKS-DRAFT.md#L1799-L1803) | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) 2106-2110 | Keyword clauses | RECOMMENDED |
| AH-1805 | [1805-1810](AGENT-HOOKS-DRAFT.md#L1805-L1810) | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) 2112-2117 | Keyword clauses | MUST, MUST NOT |
| AH-1818 | [1818-1819](AGENT-HOOKS-DRAFT.md#L1818-L1819) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2127-2128 | Preserved block | - |
| AH-1821 | [1821-1828](AGENT-HOOKS-DRAFT.md#L1821-L1828) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2130-2137 | Keyword clauses | MUST |
| AH-1829 | [1829](AGENT-HOOKS-DRAFT.md#L1829) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2138 | Preserved block | - |
| AH-1830 | [1830](AGENT-HOOKS-DRAFT.md#L1830) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2139 | Preserved block | - |
| AH-1831 | [1831-1838](AGENT-HOOKS-DRAFT.md#L1831-L1838) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2140-2147 | Preserved block | - |
| AH-1839 | [1839-1844](AGENT-HOOKS-DRAFT.md#L1839-L1844) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2148-2153 | Preserved block | - |
| AH-1846 | [1846-1848](AGENT-HOOKS-DRAFT.md#L1846-L1848) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2155-2157 | Keyword clauses | MAY |
| AH-1850 | [1850-1855](AGENT-HOOKS-DRAFT.md#L1850-L1855) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2159-2164 | Preserved block | - |
| AH-1857 | [1857-1859](AGENT-HOOKS-DRAFT.md#L1857-L1859) | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) 2166-2168 | Keyword clauses | MUST NOT, SHOULD |
| AH-1863 | [1863-1864](AGENT-HOOKS-DRAFT.md#L1863-L1864) | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) 2174-2175 | Preserved block | - |
| AH-1866 | [1866-1867](AGENT-HOOKS-DRAFT.md#L1866-L1867) | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) 2177-2178 | Preserved block | - |
| AH-1868 | [1868](AGENT-HOOKS-DRAFT.md#L1868) | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) 2179 | Preserved block | - |
| AH-1869 | [1869](AGENT-HOOKS-DRAFT.md#L1869) | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) 2180 | Preserved block | - |
| AH-1871 | [1871-1875](AGENT-HOOKS-DRAFT.md#L1871-L1875) | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) 2182-2186 | Preserved block | - |
| AH-1879 | [1879-1899](AGENT-HOOKS-DRAFT.md#L1879-L1899) | [v2-claims](Agent-Hooks-Draft-V2.md#v2-claims) 2192-2212 | Keyword clauses | MUST, MUST, MUST, MUST, MUST, MUST, MUST, MUST |
| AH-1905 | [1905-1910](AGENT-HOOKS-DRAFT.md#L1905-L1910) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2218-2223 | Preserved block | - |
| AH-1913 | [1913-1920](AGENT-HOOKS-DRAFT.md#L1913-L1920) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2225-2232 | Keyword clauses | SHOULD, SHOULD |
| AH-1921 | [1921-1922](AGENT-HOOKS-DRAFT.md#L1921-L1922) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2233-2234 | Keyword clauses | MUST NOT |
| AH-1923 | [1923-1929](AGENT-HOOKS-DRAFT.md#L1923-L1929) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2235-2241 | Keyword clauses | MUST NOT, SHOULD, SHOULD |
| AH-1930 | [1930-1936](AGENT-HOOKS-DRAFT.md#L1930-L1936) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2242-2248 | Preserved block | - |
| AH-1937 | [1937-1941](AGENT-HOOKS-DRAFT.md#L1937-L1941) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2249-2253 | Preserved block | - |
| AH-1942 | [1942-1947](AGENT-HOOKS-DRAFT.md#L1942-L1947) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2254-2259 | Preserved block | - |
| AH-1948 | [1948-1949](AGENT-HOOKS-DRAFT.md#L1948-L1949) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2260-2261 | Keyword clauses | MUST NOT |
| AH-1950 | [1950-1958](AGENT-HOOKS-DRAFT.md#L1950-L1958) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2262-2270 | Preserved block | - |
| AH-1959 | [1959-1967](AGENT-HOOKS-DRAFT.md#L1959-L1967) | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) 2271-2279 | Preserved block | - |
| AH-1973 | [1973](AGENT-HOOKS-DRAFT.md#L1973) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2285 | Reference | - |
| AH-1974 | [1974](AGENT-HOOKS-DRAFT.md#L1974) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2286 | Reference | - |
| AH-1975 | [1975](AGENT-HOOKS-DRAFT.md#L1975) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2287 | Reference | - |
| AH-1976 | [1976](AGENT-HOOKS-DRAFT.md#L1976) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2288 | Reference | - |
| AH-1977 | [1977](AGENT-HOOKS-DRAFT.md#L1977) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2289 | Reference | - |
| AH-1978 | [1978](AGENT-HOOKS-DRAFT.md#L1978) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2290 | Reference | - |
| AH-1979 | [1979-1980](AGENT-HOOKS-DRAFT.md#L1979-L1980) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2291-2292 | Reference | - |
| AH-1981 | [1981-1984](AGENT-HOOKS-DRAFT.md#L1981-L1984) | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) 2293-2296 | Reference | - |

## Original section references

These aliases resolve the original section numbers to V2 section anchors. References to the separate Agent Control Specification are unchanged.

| Original section | V2 anchor |
| --- | --- |
| 1 | [v2-overview](Agent-Hooks-Draft-V2.md#v2-overview) |
| 1.1 | [v2-scope](Agent-Hooks-Draft-V2.md#v2-scope) |
| 1.2 | [v2-key-words](Agent-Hooks-Draft-V2.md#v2-key-words) |
| 1.3 | [v2-design-invariants](Agent-Hooks-Draft-V2.md#v2-design-invariants) |
| 1.4 | [v2-trust-model-and-non-goals](Agent-Hooks-Draft-V2.md#v2-trust-model-and-non-goals) |
| 2 | [v2-terminology](Agent-Hooks-Draft-V2.md#v2-terminology) |
| 3 | [v2-interception-points](Agent-Hooks-Draft-V2.md#v2-interception-points) |
| 3.1 | [v2-ordering](Agent-Hooks-Draft-V2.md#v2-ordering) |
| 3.2 | [v2-capability-subsetting](Agent-Hooks-Draft-V2.md#v2-capability-subsetting) |
| 4 | [v2-hooksrequest](Agent-Hooks-Draft-V2.md#v2-hooksrequest) |
| 4.1 | [v2-required-core](Agent-Hooks-Draft-V2.md#v2-required-core) |
| 4.2 | [v2-hook-request-fields](Agent-Hooks-Draft-V2.md#v2-hook-request-fields) |
| 4.3 | [v2-value-domain](Agent-Hooks-Draft-V2.md#v2-value-domain) |
| 4.4 | [v2-request-extensions](Agent-Hooks-Draft-V2.md#v2-request-extensions) |
| 4.5 | [v2-unknown-members-and-unknown-values](Agent-Hooks-Draft-V2.md#v2-unknown-members-and-unknown-values) |
| 5 | [v2-hooksresponse](Agent-Hooks-Draft-V2.md#v2-hooksresponse) |
| 5.1 | [v2-verdict](Agent-Hooks-Draft-V2.md#v2-verdict) |
| 5.1.1 | [v2-decision-semantics](Agent-Hooks-Draft-V2.md#v2-decision-semantics) |
| 5.1.2 | [v2-verdict-types](Agent-Hooks-Draft-V2.md#v2-verdict-types) |
| 5.1.2.1 | [v2-verdict-base](Agent-Hooks-Draft-V2.md#v2-verdict-base) |
| 5.1.2.2 | [v2-allow-verdict-data](Agent-Hooks-Draft-V2.md#v2-allow-verdict-data) |
| 5.1.2.3 | [v2-deny-verdict](Agent-Hooks-Draft-V2.md#v2-deny-verdict) |
| 5.1.2.4 | [v2-transform-verdict](Agent-Hooks-Draft-V2.md#v2-transform-verdict) |
| 5.2 | [v2-hook-response-shapes](Agent-Hooks-Draft-V2.md#v2-hook-response-shapes) |
| 5.2.1 | [hook-agent_startup](Agent-Hooks-Draft-V2.md#hook-agent_startup) |
| 5.2.2 | [hook-input](Agent-Hooks-Draft-V2.md#hook-input) |
| 5.2.3 | [hook-pre_model_call](Agent-Hooks-Draft-V2.md#hook-pre_model_call) |
| 5.2.4 | [hook-post_model_call](Agent-Hooks-Draft-V2.md#hook-post_model_call) |
| 5.2.5 | [hook-pre_tool_call](Agent-Hooks-Draft-V2.md#hook-pre_tool_call) |
| 5.2.6 | [hook-post_tool_call](Agent-Hooks-Draft-V2.md#hook-post_tool_call) |
| 5.2.7 | [hook-output](Agent-Hooks-Draft-V2.md#hook-output) |
| 5.2.8 | [hook-agent_shutdown](Agent-Hooks-Draft-V2.md#hook-agent_shutdown) |
| 5.3 | [v2-evidence](Agent-Hooks-Draft-V2.md#v2-evidence) |
| 5.4 | [v2-result-labels](Agent-Hooks-Draft-V2.md#v2-result-labels) |
| 5.5 | [v2-response-extensions](Agent-Hooks-Draft-V2.md#v2-response-extensions) |
| 6 | [v2-host-obligations](Agent-Hooks-Draft-V2.md#v2-host-obligations) |
| 6.1 | [v2-post-action-block-semantics](Agent-Hooks-Draft-V2.md#v2-post-action-block-semantics) |
| 6.1a | [v2-session-boundaries](Agent-Hooks-Draft-V2.md#v2-session-boundaries) |
| 6.2 | [v2-block-propagation](Agent-Hooks-Draft-V2.md#v2-block-propagation) |
| 6.3 | [v2-failure-handling](Agent-Hooks-Draft-V2.md#v2-failure-handling) |
| 6.3.1 | [v2-failure-posture-on-error](Agent-Hooks-Draft-V2.md#v2-failure-posture-on-error) |
| 7 | [v2-interceptor-contract-and-composition](Agent-Hooks-Draft-V2.md#v2-interceptor-contract-and-composition) |
| 7.1 | [v2-composition-is-host-configuration](Agent-Hooks-Draft-V2.md#v2-composition-is-host-configuration) |
| 7.2 | [v2-composition-profiles](Agent-Hooks-Draft-V2.md#v2-composition-profiles) |
| 7.3 | [v2-aggregation](Agent-Hooks-Draft-V2.md#v2-aggregation) |
| 7.4 | [v2-sequential-profiles](Agent-Hooks-Draft-V2.md#v2-sequential-profiles) |
| 7.5 | [v2-parallel-profiles](Agent-Hooks-Draft-V2.md#v2-parallel-profiles) |
| 7.6 | [v2-approval-substitution](Agent-Hooks-Draft-V2.md#v2-approval-substitution) |
| 7.7 | [v2-host-declaration-document](Agent-Hooks-Draft-V2.md#v2-host-declaration-document) |
| 7.7.1 | [v2-purpose-and-scope](Agent-Hooks-Draft-V2.md#v2-purpose-and-scope) |
| 7.7.3 | [v2-members-and-defaults](Agent-Hooks-Draft-V2.md#v2-members-and-defaults) |
| 7.7.4 | [v2-surface](Agent-Hooks-Draft-V2.md#v2-surface) |
| 7.7.5 | [v2-bindings](Agent-Hooks-Draft-V2.md#v2-bindings) |
| 7.7.6 | [v2-loading-and-refusal](Agent-Hooks-Draft-V2.md#v2-loading-and-refusal) |
| 7.7.7 | [v2-equivalence-and-sealing](Agent-Hooks-Draft-V2.md#v2-equivalence-and-sealing) |
| 7.7.8 | [v2-records](Agent-Hooks-Draft-V2.md#v2-records) |
| 7.7.9 | [v2-declaration-conformance](Agent-Hooks-Draft-V2.md#v2-declaration-conformance) |
| 8 | [v2-enforcement-mode](Agent-Hooks-Draft-V2.md#v2-enforcement-mode) |
| 9 | [v2-approval-seam](Agent-Hooks-Draft-V2.md#v2-approval-seam) |
| 10 | [v2-context-identity-and-the-interception-record](Agent-Hooks-Draft-V2.md#v2-context-identity-and-the-interception-record) |
| 10.1 | [v2-identity-provider](Agent-Hooks-Draft-V2.md#v2-identity-provider) |
| 10.2 | [v2-the-jcs-sha256-provider](Agent-Hooks-Draft-V2.md#v2-the-jcs-sha256-provider) |
| 10.3 | [v2-the-interception-record](Agent-Hooks-Draft-V2.md#v2-the-interception-record) |
| 11 | [v2-reserved-reasons](Agent-Hooks-Draft-V2.md#v2-reserved-reasons) |
| 11.1 | [v2-reserved-warnings](Agent-Hooks-Draft-V2.md#v2-reserved-warnings) |
| 12 | [v2-streaming-and-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-streaming-and-parallel-tool-calls) |
| 12.1 | [v2-streaming-model-responses](Agent-Hooks-Draft-V2.md#v2-streaming-model-responses) |
| 12.1a | [v2-streaming-to-the-caller](Agent-Hooks-Draft-V2.md#v2-streaming-to-the-caller) |
| 12.2 | [v2-parallel-tool-calls](Agent-Hooks-Draft-V2.md#v2-parallel-tool-calls) |
| 12.3 | [v2-resource-bounds](Agent-Hooks-Draft-V2.md#v2-resource-bounds) |
| 13 | [v2-conformance](Agent-Hooks-Draft-V2.md#v2-conformance) |
| 13.1 | [v2-single-level-declared-surface-reported-results](Agent-Hooks-Draft-V2.md#v2-single-level-declared-surface-reported-results) |
| 13.2 | [v2-ctk](Agent-Hooks-Draft-V2.md#v2-ctk) |
| 13.3 | [v2-claims](Agent-Hooks-Draft-V2.md#v2-claims) |
| 14 | [v2-security-considerations](Agent-Hooks-Draft-V2.md#v2-security-considerations) |
| 15 | [v2-references](Agent-Hooks-Draft-V2.md#v2-references) |

## V2 editorial additions

These spans are navigation, headings, repeated table headers, and the draft status note. Digests bind the review scope: a changed or new span must be reviewed before its digest is updated. The original title, contents, headings, separators, and repeated table scaffolding are structural and are not requirements.

| V2 lines | Exact span SHA-256 |
| --- | --- |
| 1-3 | `3c3db3243e9d79c2aa3ec08f811037a9a8f6710d7685c09cc0e247268a9f947b` |
| 5 | `5ad27ec9fdce00553739860fd960044c9c8596b5314df15a0a4b77068dc3b6f0` |
| 27-29 | `6aa0b1b97bede0fb8989ed0d4b6a255b6e12df38e8cfbd5e6b7fbbab6a105924` |
| 31 | `3a551e388dd9936db8ab7651ab9eaff5d15f6ed15fd887025a2a01472bff00be` |
| 32 | `855318284243e0f148298960f84c39121fe6e099a942cadd132597d34fda5c8a` |
| 33 | `a46ab10cc435ab3112873e8cb28825bb5e0bf18a179f97b36dc02f1c8f095839` |
| 34 | `b217780dfa7366586d1c041e500015bda98a12956452f7f7f734f858b3dd551b` |
| 35 | `e388979b3158ae42f2f0cbe6c7398da0bb04f067831103ecab8cfd0a7e2a358e` |
| 36 | `889acff7acb4d91559a8cf36e55bd7bb0af4fb8b28d303b2e21a342b013fa930` |
| 37 | `2c45429f62060364e231df71ab8b078ba7aa75ed91f6e0b575cc42056c892062` |
| 39-41 | `4fc6db053f76b2c7af976fe90364eefdb71115eb551baf1fdcb9c0d8eaa823b9` |
| 43-45 | `be4a27d83c1e30c92728c803f9f90bc9b38d4530381b937f6809c341d15049e5` |
| 79-81 | `5a68a2c29d37e375fc0572bc50ee9bd0753043170890576a94acc309168feae6` |
| 88-90 | `7f2bc3c9d915d5158377d4a18cdda7093dd7d186d09fa131dbec8d6e83a0a3b5` |
| 115-117 | `1d80c42fd6488e0ae3af0cc571d9bc6076302576a063d119236f3f23c6ed90f8` |
| 151-153 | `572d041d1f237638c44316f893448c2a040a881db0185ed591e1014762658e26` |
| 174-176 | `4a44712d1ceaf1145b8846096e179808f449825008a5d26e471e7c6fe3904148` |
| 178-180 | `8282f33af48d32f0de872f785c2780de7586e29b5590fa3161f33fdcd555835e` |
| 187-189 | `438ff92ce8cf76f95e861ecd1964bdd424cf7190a0f163c0ac84c0011e1b513e` |
| 206-208 | `df20e84cd668ea40ba8eb1bb171f9a6268107d78d5d62b81a89f838f920cfbc9` |
| 214 | `f56c7124d76644f5ca0abc8ac101886cd1a20a06d160e911b006c3da6fac8f7a` |
| 216-218 | `d2ac5368333c9111431ad6fe965a4006792ffc8804f3c7e0ca8190ae0b352770` |
| 240-242 | `c2ea2372c28cdaba396f768d08ba263eafa1fa7855ddf2f130d96a4e1501327a` |
| 255-257 | `4245022888ba780d009b7f7b8359f91cd2e072a837d8b733d7ef7221cb67ac9b` |
| 351-353 | `322b406a6204ca1addee9f357da029d8bcfd9693d68bc36e393058e6f29218f0` |
| 362-364 | `4ed9f5f9cdf0c18b67d5b279604d0c277aefe3e825fdcca04b90b46e4ecb38bc` |
| 368 | `46f2b1f83043def5f4e92890de8b5b34558e97779cf88004436ba360fbd4a8fe` |
| 370-372 | `170de8f7e51aadf74713278328d2192753e52bce946ab04244bc01f943de9408` |
| 386-388 | `d8f074246b7f18e407ae7cf67b1113da1ba38533bf66faaeac23e374a6445014` |
| 397-399 | `6e56bcb0d1170e64a26f2566ee3584d7f5a246740674a1d182ddf47819f55a75` |
| 431-433 | `ace6e43f2c16557c1afd091f9fbeff646cbf0581d78df5a5239f68d98247aa80` |
| 435 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 445-447 | `94a8203488dca843ce9dc6afd876a6927405141d38ba28566c823412251631c1` |
| 488-490 | `7f9e336b6a93bffedddb82ee926747d9695e306045e132c16db0d5362b2fcbe4` |
| 492-494 | `f642b9d5d292dd2c71f38981725ef1ef49cfac8c3fd8d6e9cf881861c3afae33` |
| 499-501 | `7ec4fec677d0a4a79efc6001b4af6f4924ea93719f8fcb39d480b70a1e24a755` |
| 506-508 | `51235405d2511c8025a6af74201df346ae1ba00fd1ea85fed91bb3fa58e2a74e` |
| 513-515 | `6abfe030e4038e4e99eebbaef795a74f21503d148928f22ad91ffa943b72f9ba` |
| 539-541 | `6eb130ea6b2c0b61c52a7c2415f2ed1b31abf50c66b9756dbc15f3d181e7a858` |
| 550 | `79574d19785d113ee03dc2a54cabf501b75adf8b9c4c44b3170efe689d683e8a` |
| 551 | `f5ca19a7eb9599eef3edc9458af63ea18279ad71556b7da3308975c2af546bcd` |
| 552 | `46e5994e90de7f38f26d46f6a30e53f0387678a7cd336853e5587cf7d3414f1f` |
| 553 | `7496383bef5abe03b922f7f8c656bb0c1d54fd974568b36f2bfa6e12a990f308` |
| 554 | `76392b15665f90f7ecef952137eea5cce15cfd9476e20e51b27d252a689cb5a8` |
| 555 | `3be5b4d7e5d764c032886d3707577ab5af74e0bc576aa104fb6d090d9b6b6ce0` |
| 556 | `5ff80f372a404e5e7ae60a9f309825d9bd95dc12d6a15f4c09e8f2a1ba16bf56` |
| 557 | `6191e0ca1e31a7cef58f11ed6816576cacb7afe72fc66837652f8964a874a1f3` |
| 559-561 | `6b96c175060151fcbc65df42fbe114ac2d458b0ef7f747c7d280cef0bf92c728` |
| 582-584 | `2c02223d9508a894e9daa508bdb6bb97810bba1d15c53e9fd9441a28808bc4ac` |
| 594-596 | `49d8bde7b6d513ee369d882f39aae73b68fa8602d93e40b5ac12948d40cc0c97` |
| 598 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 600-602 | `3c4d4f93190a7d12667f8b477bb7fba76e67a0c22921d1e4febf94e01541acc3` |
| 604-605 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 608-610 | `ea5ed185044937ed9ce3ada328463e6319196e19627aa77511ff0492abca3804` |
| 615-617 | `adfb6edf5c3219e61b0e826118a1093ef1776e277cbce7bc7ab1ba9e265a44a4` |
| 622-624 | `596c1b06f8a4d13c8562be85d704bc42c0268082d63819f3469addfb13ba8f02` |
| 626 | `764a001dcf6a6130984a5b2d8054730fe715938b016acb2851996a4752926ef5` |
| 628-630 | `d7b2ae249b9d0392ffda47da871c59df104ea96767f8c22178661b77adb31a55` |
| 632 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 634-636 | `0440d7be631cc9f72f55093300f3fd157d54bd2eca8930ad11ba0dd7b07e3882` |
| 638-639 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 642-644 | `f70bb2edf24f16754ab67918a2fe5c93441fe03e91a6d9bd1502277326c4c945` |
| 649-651 | `3ce6cd8f2d1ee963050754eb3d05ff5421e7aca05ea7ce3af167ca528d1853f3` |
| 656-658 | `77087d5555a2bf16f5e6c04b45cd25fd2feda3e141f5bacb9db890b023300675` |
| 660 | `8c79e33a9facaca29108c044598cad175d024ac36773cc7a65b9301cd17fe458` |
| 662-664 | `1c71531952e04d762397bfc2953aab1c33d3b6af3179fef1637632113b323d0c` |
| 666 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 668-670 | `6e4d629682ec6bffcb55e0c31bebe62232b030efa4cef9272465a8c48dd3e549` |
| 672-673 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 676-678 | `64a5c59340f908ce148c5f189f5d81086540e2b6cc362d4a090c897d9669c4be` |
| 683-685 | `572cc607740cec8967467faa5a1f35896bb5c0b729f9babad3ddc436f4af8abd` |
| 690-692 | `8927ec80856aa0a44398620f1f36ceb14ad7efb77933ca58aa34361865a7b1c7` |
| 694 | `8c79e33a9facaca29108c044598cad175d024ac36773cc7a65b9301cd17fe458` |
| 696-698 | `903c8bd94cc9b196602b70ee0a37cf13b5be0663df2422bfcc9c776a487af31e` |
| 700 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 702-704 | `06bf71bb6751368e6521b0559a82846e93c60c48c544d6d2ca67554c1c1aad29` |
| 706-707 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 710-712 | `b60f7f3b20d1105b85445473fe6cc0177d2622cdf56ca666f335012c2068b382` |
| 721-723 | `530a6fd950cf094780e3e8bd4973fa5dea27fdf30e79169b0b19f362a73f2d99` |
| 728-730 | `c6dbbbab26f709900d38e5b860cd51ebf39eef31c73725d71ace1930155413d9` |
| 732 | `1a6ee7fe6219c69e3f1a7feb04132d1b3629e4da155b8ae69e6614821a166ea3` |
| 734-736 | `0a0e7134449f55b4828bbd7dad71dd96c8e765461bfe5c03e7d2c4e5801b3f66` |
| 738 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 740-742 | `0b0915d0cef7e5bd214c3725298e7307fa40858bc644fd90dd2e950940104717` |
| 744-745 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 748-750 | `ba18ca64478f9ebb70d0e696429018eff21599aa6bdb70eb2c0731dd219e1802` |
| 755-757 | `93d89348781aea4e316d2537a53ce0665acf9fc0b1416ae43f906660c0092fd0` |
| 762-764 | `a847f9696a88292ca6e2913872c14d7efd57e26f53e25dff368e52ed88102f16` |
| 766 | `05615a3c2eee1e0a1bc8859e60fcdd6cc77f7074115c64640c99b7ca5c0f1a51` |
| 768-770 | `2943ddcc06c8f5dbc28731216d9b73d45a435675c23c1fd050f5a156648cee7b` |
| 772 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 774-776 | `6255987501269ec5efeada38b79bf96fecb6ab6158b3de56728bfa208e232144` |
| 778-779 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 782-784 | `74cae833e3446bdfffa9097a7918f476c718d1ae6f36bfe431c653c0ae0c9fd2` |
| 793-795 | `211dab8574660aa7323eab4cd1f59a6a56706fda17034b9f122af5c708463172` |
| 800-802 | `3c9812e98cf4b8c9971548de7f06746c84dc66663af1718e514ee7fca2bd4269` |
| 804 | `3d76507c232df88c64c1e6d6798a5fdefa3c38c00420d544253bb0b98aa0e466` |
| 806-808 | `6c39b2f0642053df39d36345954da89a4ef07a7fa237b639d390bf95acba4fcb` |
| 810 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 812-814 | `de574a3fc3f71e1b291c5ecae8593e7429bb41a325d8be26152224feda10e73c` |
| 816-817 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 820-822 | `cc5dfd8e3336e1f4f5e7867556dcf2407ffc67487d351798e1a42a20acbd7f32` |
| 827-829 | `d1bb9acf4a105e79a5722162547fced9ef1d2c24749c68544fbe04ab801bf3fa` |
| 834-836 | `6dd200302c0cf9955d30d6f9aa3ae3019b4b115ee3472d3134b8afd49a984ce7` |
| 838 | `c0029c9fa3bd56e7dd2291d36404aaf7ec335bfa9f24d24880729df9c63e1167` |
| 840-842 | `85650e2dfe5f93d367b014b9b40d705347f276f4999ac3313748fd04cecb1bc4` |
| 844 | `96d3789d817199080d416ff832d00c0f1877b4ef23c3771ebc107be46e9f13be` |
| 846-848 | `8a00bc3e61f2b386dc143a5202164b6188f9067a8115292eafa2fe0916259e42` |
| 850-851 | `248e3d0de67b551e359c7ca463e91d994078d5ffaaaca22c1d883f466d8b8211` |
| 854-856 | `bf7dd8847c363e24778ced0430403fdf761ec70163737edbef1d75642651a5ff` |
| 861-863 | `c573b6160a10bc4cb0b2cf680da921d71986495356591bd23fd6b13d3de9c852` |
| 868-870 | `25a9939bb2bcc23f5252bd9624f619d8ca4e96d19aa2c62a09c8caeba90b6d67` |
| 872 | `764a001dcf6a6130984a5b2d8054730fe715938b016acb2851996a4752926ef5` |
| 874-876 | `18b35e90bb367d68d33164cd4b7393ed849fb135f9a4c8c83cad9b3953165909` |
| 878-880 | `2949459e09cb925568f2f978ffe871631a8da6ae1324049dadf0363b84786ef2` |
| 893-895 | `ce3bd4e0ce0669170cc565d03d6330efae343e7f2d989af1c04f5528d3c012fd` |
| 903-905 | `da474ee09ed96e8fe058e9885be37e5deeffe50e8de137b49c7b01caccde2a36` |
| 921-923 | `0f7f047817e6db4fbe1673feda75f7f361580273059becdabe5178de4354daa8` |
| 930-932 | `a67ed939e5a0d4d4fa830f0a4787a993e93563ceec920286cfe9343b86db7e8e` |
| 956-958 | `ffc4ff02ab8661af1e14ba0998de90119fcd7dd2e68ccc40f9af8d9993fa9651` |
| 1055-1057 | `ab910e23a35d83b91755f8f58bc052d0727cb0105c927d3993f8c3b33e858209` |
| 1117-1119 | `0ee396205383c65bba744253177449733a759dfdcad687c4f238d4a8ef7ea9a7` |
| 1129-1131 | `72c946329f1a0f0d204e316810f0affc6c55abe5e0eed12a3d507b94167cee91` |
| 1173-1175 | `ccc6320bdb7c826d61666eaf3a8fd45d7ad52171be116314ec5b6536a6f8279d` |
| 1204-1206 | `f37e00f5b35bd51a6725452c6e69f19643149bb7b8ccb431c085111452b96e13` |
| 1270-1272 | `8867893b5a40b63be2cc19228972eea009ab1d2af0f2e6bad8877d6fdbc44d81` |
| 1314-1316 | `77db10eef0918b87f50d7a1cb59bfa53bcec1326e06b9823f25d352b32c866c2` |
| 1328-1330 | `10978619fb8cd36113287be29e41d24fc08ea0b7b8d921cea69b8a888211415d` |
| 1334-1336 | `28a983e6c0538b9df1726a3324bee34c0c3c9a6d04f57fec531cd928dfa344c2` |
| 1352-1354 | `a7918e053f00b55cbe47bb4b74e589bb1be59e2b65e8d35fae367d3a7d1f3734` |
| 1408-1410 | `071cb58fba5d224eccdc26a0bef355ec893b7e1f49fef1b472096e39463dfb23` |
| 1445-1447 | `bab4532d45a1a69d44ebed1c04c42b3295b4f16fd446a498a70e412c367089aa` |
| 1489-1491 | `855fc1b2b6f43c9b5e818af608f9d97bbc51aa26ef18305b566c879d4fe94208` |
| 1555-1557 | `37a999db15dc383aa521500839cc686491959d68f3ec989de851a2855155d9a9` |
| 1584-1586 | `664440a25f5576964d73ca4e977c7fa953d0d0fb2c7396d92eb704938979bf18` |
| 1609-1611 | `dc4c9f2cb4eb878417b7318c4abadac449658140f74f46e010ac18b8fb519770` |
| 1628-1630 | `8f8e2c1b8071c727c837d2ae2800e776cdb6f3c106db1657447694082a587d67` |
| 1641-1643 | `ea1b04952f916fc5350e0977556549dda8ae0aa1e5c8d2003a86363e4bb7a948` |
| 1718-1720 | `8302a7b1bc8753b88453d018c7584edba3c48661a9d429f9d24fdd86e0deb7b2` |
| 1724-1726 | `d8332c88f9b3ef7fb26e18f082ceaab19bc5e8860efff214467cbfa99cfcef85` |
| 1773-1775 | `34466e191347ca780b3e28753018a0aef4b1262ca32f8f027a9292e0401e3f63` |
| 1824-1826 | `de3230c37725caca0e38d09fe6bcdaff1f327959e0eba9a2c684689cb8a5f8bb` |
| 1919-1921 | `f3208c4843687166c3551147d4ad629763b21b639249cf1cc7ebd912a4b7670c` |
| 1954-1956 | `e3e2d60fa38fcfac5b08645c795fd91861a38c373d228b292b21b45380d079a0` |
| 1971-1973 | `efb8ee13e7d066e0d55f6ab92f69f80ecb164a962dce4a48b9d1b51875ecf45b` |
| 1977-1979 | `85a321d4c30021d77f19c54ea0ddc633935e238b6d8ac61798a1c018621ff8b3` |
| 2044-2046 | `2eab99a7493bbb76eb5a6177613f50e6296d45c391165332d1ff8490ba30f209` |
| 2074-2076 | `89d4fc37bbbd82ef5842334550b3bc77a8a0260366261ddc41c1643a1c24d057` |
| 2094-2096 | `6c5be523b46e18107d8219e6d89d6c1093dc3f4a2ac1942a3b9b90303d128ead` |
| 2119-2121 | `c283f1cad449e10756428efde78d4405bbe39d110f80359d1b73022c934da3a5` |
| 2123-2125 | `7e040a9e9b204e4f6ea1df999507e401aac16dc908bd48e1464f394c0f82ecb0` |
| 2170-2172 | `8984737cf781873f0431b00a73b5aeef3c43f2c450ca8eebf52305dd82b24702` |
| 2188-2190 | `368f39fdda95a8cc90c794ad011fc1016613a9640a5496d8681ec8e4887c8c68` |
| 2214-2216 | `5c5a6d99124fbce3a7fbfbe4edb3f069af8b41996572794fbebdb31398277f49` |
| 2281-2283 | `e4d115f0600eacea5b52ab2152b36a3198f61a28e7dbe7f92351592119f28585` |
