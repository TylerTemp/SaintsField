# Changelog

## 5.34.0 ##

> [!WARNING]
> Contains breaking changes

1.  Add: `LayoutStart` now can omit the group name and will auto gives a random string for group name. Useful if you just want to group some field together
2.  Add: `[LayoutPop]` as an alias of `[LayoutEnd(".")]` for quick upwalk. Useful for tab scope
3.  Fix: Auto validator now skip `info`/`none` type for `[RequiredIf]`; also fix auto validator didn't treat `[Required]` as a config provider when working together with `[RequiredIf]`; Fix `[RequiredIf]` didn't check conditions correctly.
4.  Fix: Auto getters refresh/clean button now shows as expected
5.  Fix: `FindObjectsByType` / `GetInScene` passed-in `EXP` works will not get ignored now
6.  **Breaking Change**: Auto getters now default to `EXP.NoAutoResign`. Use Saints Field Config to override the default. The SaintsField picker replaces Unity's picker. The deprecated flags `NoPicker`, `KeepOriginalPicker`, `NoMessage`, are ignored. Mismatches no longer show an info box, so `Message` will behaves without an info box, which may not be what you want so plz remove it if you're using it. `EXP.Silent` is deprecated and should be `NoAutoResign`.

    Auto validator now will always check Auto Getter unless it's "JustPicker".

## 5.33.5 ##

1.  Fix: Auto Getter Toast got the wrong window when clicking from hierarchy window
2.  Fix: `ReferencePicker`/`TypeReference` failed if the target type is nested under a class/struct
3.  Fix: `Expandable` foldout overlap in Unity 7k

## 5.33.4 ##

1.  Fix: SaintsEvent now allows you to pick a backend from `Momory Pack`, `Odin Serializer` or `Unity Serialization`.
    I dont write a migration script. If you need to migrate backend data, plz open an issue.
2.  Improve: a bit proformance improve on SaintsEvent invoke

## 5.33.3 ##

1.  Add: Toast can be dismissed on click if its not a defered type
2.  Fix: Toast will not shift upward a bit when collapse -> expand
3.  Fix: Auto Getters now use toast instead of scene view notice. Fix a name display when change an element of a list/array

`com.unity.serialization` has now been [marked as deprecated](https://discussions.unity.com/t/coreclr-scripting-and-serialization-update-june-2026/1723299) by Unity... I'm still thinking how I should handle the `SaintsEvent` component... :(

## 5.33.1 ##

1.  Add: Unity Cli support for Auto Validator
2.  Add: Auto Validator now support for `[Obsolete]` fields and data types
3.  Add: SaintsEditor now shows an warning box for `[Obsolete]` fields and data types
4.  Fix: Tweak color for `ShowInInspector` for Unity 7k
5.  Fix: LifeCycle mark for Unity 6k.5

## 5.33.0 ##

1.  Fix: Re-work of Auto Validator [#458](https://github.com/TylerTemp/SaintsField/issues/458). Will support cli batch calling soon so you can run it on your build pipline
2.  Fix: `ShowInInspector` for `BoundsInt`, `RectOffset`
3.  Fix: Add drawer for `Matrix4x4 ` type for both serialized type and `ShowInInspector` [#459](https://github.com/TylerTemp/SaintsField/issues/459)
4.  Fix: Horizontal layout didn't down-pass for normal class/struct
5.  Fix: `ShowInInspector` list/array didn't remember its foldout status

## 5.32.4 ##

1.  Fix: Unity Issue: when add element for an empty list, the default value is not used. [#449](https://github.com/TylerTemp/SaintsField/issues/449)
2.  Fix: Possible OutOfIndex error when deleting elements from list/array

## 5.32.3 ##

Fix: Struct value not got re-fetched for dropdown component [#457](https://github.com/TylerTemp/SaintsField/issues/457)

## 5.32.2 ##

1.  Fix: `ShowInInspector` now also back-write just like `Button`. Fix [#456](https://github.com/TylerTemp/SaintsField/issues/456)
2.  Fix: Auto getters failed to get for GameObject fields
3.  Imrpove: Toast now shows a timeout bar
4.  Improve: improve the loading animation


## 5.32.1 ##

1.  MaterialEditor Fix: `FormerlySerializedAs` now drops the former field value after apply, make it behaves more like original
2.  MaterialEditor Fix: refresh on changes, improve the behavior of Min/Max

## 5.32.0 ##

1.  Experimental: Material Editor [#358](https://github.com/TylerTemp/SaintsField/issues/358)
2.  Fix: `LeftToggle` messy label text [#454](https://github.com/TylerTemp/SaintsField/issues/454)

## 5.31.9 ##

1.  Add: Support Unity 6000 `RenderingLayerMask`
2.  Fix: `ShowInInspector` now work with Unity builtin `Delayed`
3.  Fix: `Dropdown` sometimes gave a vertical scroll when there is enough space

## 5.31.8 ##

Fix: `[InspectorOrder]` (Unity builtin attribute) is now supported by SaintsEditor, `EnumToggleButton`, `Dropdown` etc.

## 5.31.7 ##

1.  Add: `ShowInInspector` now work with Unity builtin `ColorUsage`, `Multiline`, `TextArea`, `Min`, `Range`, `GradientUsage`, `EnumButtons`
2.  Fix: Slightly visual adjust for `ShowInInspector` border gap

## 5.31.6 ##

1.  Fix: when falling back to IMGUI, the drawing calculator might get an incorrect base height, which makes the element out of space. e.g. Wwise Event Drawer.
2.  Fix: when falling back to IMGUI, right click context menu was missing in some Unity version
3.  Fix: when falling back to IMGUI, label width might get incorrect

## 5.31.5 ##

1.  Improve: `Unit` can now work with `PropRange` etc just like `Adapt`. `Adapt` is now deprecated. Now you dont need to remember two attributes for different cases which has exactly the same actul functionality...
2.  Fix: `Unit` dropdown can be very narrow on old Unity.

## 5.31.4 ##

1.  Fix: `Above/BelowText`, `[Below]InfoBox` etc. can be searched correctly
2.  Improve: Layout with title now can hide when no children match the search
3.  Fix: Searching tabs now will show all tab content, and clean search will HIDE not-selected tab items

## 5.31.3 ##

1.  Fix: Callback upwalk/downwalk could get a wrong invoke target and fail
2.  Fix: Element cell (SaintsDictionary/Array/List etc.) could not process displayable style playa attributes
3.  Fix: Downpour system callback

## 5.31.2 ##

1.  Add: Basic ability for downpour system (callback not supported yet)
2.  Fix: Improve how SaintsList/SaintsArray rendered, remove some nested unnecessary label element

## 5.31.1 ##

1.  Fix: script reset might trigger `ShowInInspector` error
2.  Fix: list/array with `ArraySize` which comes with fixed length can now disable the size input
3.  Chore: Split the SaintsEditor attribute for the Downpour system (still wip)

## 5.31.0 ##

1.  Add: `Button`/`ShowInInspector`(on function) now save and restore the parameters within the Editor session
2.  Fix: SaintsDictionary/SceneReference/SaintsList/SaintsArray might give an error when deserialize, especially when it's running on non-Unity-main-thread. This error only happens in Editor mode.

## 5.30.11 ##

1.  Fix: auto getters like `GetByXPath` might returns the wrong target due to the downpour refactory since 5.30.10
2.  Fix: compile error on Unity 6000.0~6000.2 [#448](https://github.com/TylerTemp/SaintsField/issues/448)

## 5.30.10 ##

1.  Fix: inline buttons throw errors due to 5.30.7 refactory
2.  Fix: Clean a log line

## 5.30.9 ##

Fix: Unity Dictionary Drawer disallow re-bind and lose response [#447](http://github.com/TylerTemp/SaintsField/issues/447)

## 5.30.8 ##

1.  Fix: Unity Dictionary Inspector display incorrectly for Unity 6000.0 Serializable Dictionary [#447](http://github.com/TylerTemp/SaintsField/issues/447)
2.  Fix: `Flags` enum `Everything` didn't use the target type's cap [#446](https://github.com/TylerTemp/SaintsField/issues/446)

## 5.30.7 ##

1.  Fix: error shown for `OnEvent`/`OnButton` when selecting away
2.  Add: callback for `ShowIf`, `EnableIf`, `LabelText` etc now also use the XPath-like syntax, allowing more complex DSL
3.  Add: `@as(T)` and `@not-as(T)`  for XPath
4.  Chore: Improve the Downpour system (still wip)

## 5.30.6 ##

1.  Fix: multiple border rendering for `Table`; fix table fields are a bit off-view for some type of field
2.  Add: `Table` now supports search the whole table or by columns, and supports paging
3.  Add: `Table` now works with `ShowInInspector` and `Button`

## 5.30.5 ##

1.  Fix: `Clips` can not track property changes for serializable class/struct type
2.  Add: `Chips` now support type searching callback, which gives you experiences like MUI's [AutoComplete](https://mui.com/material-ui/react-autocomplete/#asynchronous-requests) experiences.
3.  Fix: In some cases (where Unity does not give any API for tracking) the blue bar for prefab modification is not shown/hidden correctly after change/revert

## 5.30.4 ##

*   `ShowInInspector` for `UnityEvent` type now can show runtime callbacks (added by `AddLisenter(...)`)
*   You can remove runtime callbacks with it
*   You can invoke that `UnityEvent<...>` in inspector. If it requires prameters, you can input it manually

## 5.30.3 ##

1.  Fix: `[Chips]` could throw when the inspector rebuilt immediately after a domain reload
2.  Add: `[ValueButtons]` and `[EnumToggleButtons]` now support `EObsolete` to remove, disable, or include obsolete enum values
3.  Fix: `[EnumToggleButtons]` now can properly handle enum which has the same value

## 5.30.1 ##

1.  Fix: `LabelText(null)` not work in some cases
2.  Fix: `[Chips]` did not work with `LabelText`
3.  Fix: Out of screen issue if `[Chips]` option list is very long
4.  Fix: `Chip` element line warpping overflow when text is long and space is insufficient
5.  Fix: Missed `[Chips]` right click context menu; Missed blue bar for prefab edited; did not support drag'n'drop
6.  Add: `[Chips]` now supports `icon`, `color` if the options are `Dropdown<T>`

## 5.30.0 ##

1.  Add: `[Chips]` to edit array/list values as chips
2.  Fix: Empty `Table` displayed an extra blank container

## 5.29.5 ##

1.  Add: `[OnInspectorInit]`
2.  Add: `[OnInspectorDispose]`
3.  Fix: rich text sub field failed to obtain the value.

## 5.29.4 ##

1.  Fix: `SceneReference` darg fix [#445](https://github.com/TylerTemp/SaintsField/issues/445)
2.  Fix: `SceneReference` now refreshes when scenes in Build Settings change
3.  Rename: `AssetFolder` -> `AssetsFolder`; `ResourceFolder` -> `ResourcesFolder` (Old name is kept but marked as obsolete)
4.  Add: `AssetsFolder` and `ResourcesFolder` now have a button to locate the selected folder in the Project window.

## 5.29.3 ##

1.  Add: `LeftToggle` now works with `ShowInInspector` & `Button`
2.  Add: `ResiableTextArea` add `bool inline=false`, `int minRow=0` parameters
3.  Internally changed the implement of list. Might cause some issue... I'm still working on the downpour system. Gonna need some time...

## 5.29.2 ##

1.  Fix: `ValueAttribute` did not work for `SaintsDictionary`
2.  Fix: LayoutShowIf (and some other attributes) show error dialog when using the name of a member [#443](https://github.com/TylerTemp/SaintsField/issues/443)

## 5.29.1 ##

1.  Fix: `SaintsArray2DR<T>` failed to serialize in some cases
2.  Fix: some fields failed to deserialize when `Instantiate` from prefab

## 5.29.0 ##

1.  Add: `Toast.*` to show a toast at current window
2.  Add: `SaintsEditorWindow.EditorToast*` to show a toast at Saints Editor Window

## 5.28.0 ##

1.  Add: `SaintsArray2DR<T>` to serialize two-dimensional rectangular array
2.  Add: Extended Serialization now can serialize `T[,]` type.

## 5.27.1 ##

Fix: `MinMaxSlider` incorrectly backwrite slider limit value and override the correct value [#441](https://github.com/TylerTemp/SaintsField/issues/441)

## 5.27.0 ##

1.  Add: `Unit` For different unit for numbernic types
3.  Add: `Adapt` now supports `SaintsDecimal` (together with `PropRange`, `MinMaxSlider`)
4.  Fix: `MinMaxSlider` got value reset when select; left handle did not respect step

## 5.26.5 ##

1.  Fix: Extended Serialization may failed to generate the namespace if you have duplicated name part in name space
2.  Fix: When enabling Wwise support, it'll add 2025 marco if Wwise in project is 2025

## 5.26.4 ##

1.  Handles now respect Unity's toolbar - Tool Handle Positon - Center/Pivot mode
2.  Wwise support is disabled by default. Please use `Tools` - `Saints Field` - `Enable Wwise Support` or add marco `SAINTSFIELD_WWISE` to enable it.

## 5.26.3 ##

Add: Support for Wwise 2025

> [!TIP]
> Wwise 2025 in Unity only set the 2024 marco. Please manually set a `WWISE_2025_OR_LATER` so SaintsField can switch to the new API.

## 5.26.2 ##

1.  Fix: `ShaderParam` no longer support `integer` type because `Shader.PropertyToID` is not the same between runtime.
2.  Fix: `SaintsEvent` invoke error
3.  Improve: `SaintsEvent` now cache the method delegate for a better performance
4.  Add: `ShaderParam` data type to easily hold a shader name and auto convert to (and cache) `Shader.PropertyToID`.

## 5.26.1 ##

1.  Add: `DOTweenPlay` now support parameters
2.  Fix: `PropRange` slider bar did not work when drag

## 5.26.0 ##

1.  Add: `ShowInInspector` now support decorator attribute [#437](https://github.com/TylerTemp/SaintsField/issues/437)
2.  Fix: possible wrong order when mix decorator attributes with others
3.  Add: `PositonShowIf`/`PositionHideIf` etc. for handle attributes [#425](https://github.com/TylerTemp/SaintsField/discussions/425)

> [!CAUTION]
> `MakeRenderer` API has been changed. if you override renderers for `SaintsEditor`, you need to update the code.

## 5.25.13 ##

1.  Improve: `ListDrawerSettings` now use menu button to toggle paging, searching etc.
2.  Changes: `ListDrawerSettings` now can use menu button to control how you want it to be searched. `string overrideSearch` is now deprecated and has no effect at all as this is now merged into menu button
3.  Improve: If you have `SaintsEditor` enabled, the default list/array will be rendered like it has `[ListDrawerSettings(searchable: false)]`, and you can still toggle the search in menu button.
4.  Fix: Safely enumerate assembly types everywhere for Unity 6000.4. [PR#436](https://github.com/TylerTemp/SaintsField/pull/436) by [@Insprill](https://github.com/Insprill)
5.  Add: `[SaintsDictionary]` now support `extraSearch` to define a custom search function. Fix [#432](https://github.com/TylerTemp/SaintsField/issues/432)

## 5.25.12 ##

Fix: `ListDrawerSettings` broken due to 5.25.7 change

## 5.25.10 ##

1.  Fix: Type Reference now sort the types by its name
2.  Fix: Package didn't work if `Addressable` package is not installed

## 5.25.9 ##

Fix: Serialized Binding due to last version refactory. [#431](https://github.com/TylerTemp/SaintsField/issues/431#event-29491255868), [#434](https://github.com/TylerTemp/SaintsField/issues/434)

## 5.25.8 ##

1.  Fix: Multiple targets editing works as expected for many custom field types. Fix [#431](https://github.com/TylerTemp/SaintsField/issues/431)
2.  Fix: Unity 6k.5 code unload issue for type reference and SaintsEvent
3.  Fix: If the resource was in addressable and get deleted later, `RequiredIf` now can properly give error box.

## 5.25.7 ##

1.  Add: SaintsDictionary (and `[ShowInInspector] Dictionary<>`) now has a menu button to toggle paging, searching, and scriptable object searching. Fix [#428](https://github.com/TylerTemp/SaintsField/issues/428)
2.  Fix: `[ShowInInspector] Dictionary<>` constantly repaint on value changed
3.  Fix: `AssetPreview` shown an empty space if the target has no preview of any kind
4.  Change: `AssetPreview` default width & height to 128. This makes interactive preview do not shows too big by default

## 5.25.6 ##

1.  Fix: Use CurrentAssemblies for getting assemblies in Unity 6000.4+ by [@Insprill](https://github.com/Insprill) on [PR#426](https://github.com/TylerTemp/SaintsField/pull/426)
2.  Improve: Source Parser no longer write to files to reduce file IO on huge project
3.  Improve: Source Generator/Parser optimized [#401](https://github.com/TylerTemp/SaintsField/issues/401)

## 5.25.5 ##

Fix: Remove UI Toolkit support for Animator and make it a [plugin package](https://github.com/TylerTemp/SaintsFieldAnimatorEditorHijack) instead. fix [#423](https://github.com/TylerTemp/SaintsField/issues/423)

## 5.25.4 ##

Fix: `ShowIf` not co-op with `AboveText`/`BelowText`

Note: the idea about how the attributes of show-hide/enable-disable control is confusing in some cases. I still need to adjust these related logic (maybe separate them with their stand-alone control, instead of upside down applying chain?)

## 5.25.3 ##

1.  Fix: `PropRange` reset value for `int`, `uint` type
2.  Fix: `PropRange` can not correctly precision for float when manually input the value in box. E.g. input "4.1" became "4.099999"

## 5.25.2 ##

Add `Awaitable`(`Awaitable<T>`) async functions for:
*   `Button`
*   Above/Below/PostField-Button
*   `Dropdown`
*   `ValueButtons`

## 5.25.1 ##

Fix: `FieldLabelText` property walk broken

## 5.25.0 ##

1.  Add: `Layout` now support `ELayout.LabelField` [#420](https://github.com/TylerTemp/SaintsField/issues/420)
2.  Fix: `Toggle` in horizontal layout not get current label position

## 5.24.0 ##

1.  Unity Fix: You can now enable UI Toolkit support for Animator, which allows you to use UI Toolkit attribute/field type in `StateMachineBehavior`. Menu: `Tools` - `SaintsField` - `Enable UI Toolkit To Animator`
2.  Add: You can now apply SaintsEditor to `NetworkBehavior` by `Tools` - `Saints Field` - `Enable SaintsEditor To NetworkBehavior`
3.  Add: You can now apply SaintsEditor to Scriptable Renderer Data by `Tools` - `Saints Field` - `Enable SaintsEditor To Scriptable Rendererer`
4.  Add: `Table` now saves col's width if you drag it

## 5.23.4 ##

Add: Layout attributes now support `paddingLeft` and `paddingRight` to work like field indent. [#419](https://github.com/TylerTemp/SaintsField/issues/419)

## 5.23.3 ##

1.  Fix: Class-level `InfoBox`/`BelowInfoBox` did not render in `SaintsEditor` [#418](https://github.com/TylerTemp/SaintsField/issues/418)
2.  Add: `SaintsDictionary` key/value columns can now remember the resized width (requires Unity >=6k for UI Toolkit) in editor session

## 5.23.2 ##

Fix: `ShowInInspector` now can display/edit `Nullable<>`

## 5.23.1 ##

1.  Rename: `FlagsDropdown` now uses "TreeDropdown" drawer
2.  Fix: `FlagsDropdown` cast error when toggle bits
3.  Fix: for enum flags, when selecting all bits (either by selecting every item, or selecting "Everything"), it now
    set values to `~0` (all bit on). This is the default behavior of Unity. This affects:

    *   `FlagsDropdown`
    *   `EnumToggleButtons`
    *   extended serialization for `long`/`ulong` type of enum flags
    *   default drawer of enum flags if you have SaintsEditor enabled

4.  Add: `FlagsDropdown`, `Dropdown` add option `bool slashAsSub` so you can control path separator for different situations
5.  Fix: `FlagsDropdown` button did not use `InspectorName` if there is an all-bit-on defined

## 5.23.0 ##

1.  Fix: Layout system didn't read the correct field order when Unity changes the marco which lead to field changes
2.  Improve: Use `IIncrementalGenerator` for a better code generation/parsing [#401](https://github.com/TylerTemp/SaintsField/issues/401)
3.  Add: `[Show/Hide/Enable/Disable-If]` for `Above/Below/PostField-Button` [#414](https://github.com/TylerTemp/SaintsField/issues/414)

## 5.22.4 ##

1.  Fix: `Table` dragging gave an error and failed [#417](https://github.com/TylerTemp/SaintsField/issues/417)
2.  Fix: When falling back to UI Toolkit drawer, the element is not get `Bind()` to serialized object and failed to write serialized data to disk [#416](https://github.com/TylerTemp/SaintsField/issues/416)
3.  Fix: `SaintsInterface` did not correctly reset value if you drag a GameObject that does not fit in.
4.  Add: `SaintsInterface` now gives a warning to consle if the dragged target does not fit in.

## 5.22.3 ##

Support async callback (`ienumerator`, `Task<Dropdown<T>>`, `UniTask<Dropdown<T>>`) for Dropdown & ValueButtons for options that need time to load

## 5.22.1 ##

1.  Add: `ReferencePicker` now can use the custom drawer if the target type has one
2.  Fix: Old unity (<= 6k.0) did not have default context menu for some type of fields
3.  Fix: an error when editing a `char` type field
4.  Fix: a warning when using `string` for `[AnimatorState]`
5.  Unity Fix: Fix a Unity's issue that when a list of class which contains SerializeReference field, the `+` button of list will reference the same SerializeReference field value instead of clone a new one [#413](https://github.com/TylerTemp/SaintsField/issues/413)

## 5.22.0 ##

1.  Add: `PrefixToggle` to put a toggle field ahead of a field
2.  Add: `InputEnableIf`/`InputDisableIf`/`InputReadOnly` to enable/disable the input field, rather than the whole field area.
3.  Fix: `AboveButton`/`BelowButton`/`PostFieldButton` gave error for static method calling if using `:static.function.name`

## 5.21.5 ##

1.  Add: When collapsed, `Table` now displays text info of the target cell, instead of squeezing it.
2.  Add: Clicking on a collapsed cell now expands `Table`.

## 5.21.4 ##

1.  Add: Table rows now allow to fold/expand just like Unity's list [#402](https://github.com/TylerTemp/SaintsField/issues/402)
2.  Fix: Table shown an empty row if the target Object has class attributes

## 5.21.3 ##

1.  Fix: `Tooltip` did not work [#412](https://github.com/TylerTemp/SaintsField/issues/412)
2.  Unity Fix: If you have SaintsEditor enabled, fix Unity `Quaternion`, `ExposedReference<Object>` not work with `Tooltip`
3.  Fix: `SaintsArray` could not correctly rendered
4.  Fix: an `Addressable` error

## 5.21.2 ##

1.  Add: `Button` and field buttons (`AboveButton`, `BelowButton`, `PostFieldButton`) now support:
    *   `async Task`, `async Task<T>` functions
    *   `async UniTask`, `async UniTask<T>` functions if you have `UniTask` installed
2.  Improve: When first installed, avoid an error that SaintsFieldConfig is not correctly generated/loaded, and gives a warning instead

## 5.21.0 ##

1.  Add: `OnDropdownChanged` to bind `TMP_Dropdown.OnValueChanged` event to method
2.  Add: `OnToggleChanged` to bind `Toggle.OnValueChanged` event to method
3.  Add: `OnSliderChanged` to bind `Slider.OnValueChanged` event to method
4.  Add: `OnInputField*` to bind `TMP_InputField`'s related event to method:
    *   `OnInputFieldChanged`
    *   `OnInputFieldEndEdit`
    *   `OnInputFieldSelect`
    *   `OnInputFieldDeselect`
5.  Fix: If the target is a pure IMGUI drawer, fix `LabelText` could not apply a proper label

## 5.20.0 ##

1.  Fix: More input can be applied by `GUIColor`
2.  Fix: `ArrowHandleCap` could not correctly pointing at the exactly point
3.  Fix: Set a bit delay for `MinValue` & `MaxValue` auto correction so when you have both but conflicted values, it now don't trigger a loop call (stack overflow)
4.  Add: `CompInfoBox` to draw component top info boxes
5.  Add: `CompText` to draw component top text with `AboveText` behavior

## 5.19.0 ##

1.  Remove "Build in Data" from Addressable group as it's a reserved group by Unity. Adding anything inside will not be accessible
2.  [IMGUI]: IMGUI overhaul so most attributes work in custom drawers
3.  Add: Sign unity package as Unity 6 required

## 5.18.9 ##

1.  Add: Support for Unity 6000.5
2.  Fix: Deprecated error on Unity 6k.5 [#409](https://github.com/TylerTemp/SaintsField/issues/409)
3.  Fix: Compile error if `SaintsEvent` not enabled
4.  Fix: `<field=control/>` tag where `control` is not correctly parsed

## 5.18.7 ##

1.  Fix: `AnimatorState` error if the target is a unity object null
2.  Fix: `Dropdown` now support the old data type and gave an deprecation warning

## 5.18.6 ##

1.  Unity Fix: When nested list view, only one element will be styled as focused, fix [#279](https://github.com/TylerTemp/SaintsField/issues/279)
2.  Fix: `Table` with all footer buttons hidden, there was an empty container at the footer
3.  Improve: `ListDrawerSettings` now always have the border with a total number field, just like Unity's default list drawer.
4.  Improve: `Table` content now styles the same way as Unity's default list drawer
5.  Add: Support Spine 4.3 [#403](https://github.com/TylerTemp/SaintsField/issues/403)
6.  Fix: Dropdown broken due to last refactory

## 5.18.4 ##

1.  Improve: When in Horizental layout, if the target drawer is not from SaintsField, and it does return a `BaseField<>` type, the drawer will be break into 2 rows. This effects horizental layout, `SaintsDictionary`, `Table`. [#400](https://github.com/TylerTemp/SaintsField/issues/400)
2.  Fix: `OnEvent`/`OnButtonClick` now work with search function

## 5.18.3 ##

1.  Rename: Rename dropdown related types to easier remember. The old names can still be used.
2.  Change: Handles context menu changed to `shift`+`right click` in scene view to avoid conflict with Unity's default context menu

New Name | Old Name                 | Used By
---------|--------------------------|----------
`Dropdown<>` | `AdvancedDropdownList<>` | `Dropdown`, `AdvancedDropdown`, `TreeDropdown`
`MenuDropdown<>` | `DropdownList<>` | `MenuDropdown`

## 5.18.2 ##

1.  Fix: `ShowInInspector` incorrectly handled enum types and gave underlay types instead [#398](https://github.com/TylerTemp/SaintsField/issues/398)
2.  Fix: "Auto Getters" did not work with `SaintsSerialized` (e.g. interface type)
3.  Fix: "OnEvent" was not able to actually bind the method due to last refact.

## 5.18.1 ##

1.  Fix: `ShowInInspector` can not properly update field inside a non-UnityObject class/struct type [#395](https://github.com/TylerTemp/SaintsField/issues/395)
2.  Improve: `ShowInInspector` now use Button to toggle between `null` and instance when there is only one type avaliable for the target type
3.  Fix: `ShowInInspector` did not clean the UnityObject field when switching from UnityObject type to non-UnityObject type
4.  Fix: `SaintsHashSet` attribute gave error because it did not work with downpour system [#396](https://github.com/TylerTemp/SaintsField/issues/396)

## 5.18.0 ##

1.  Add: "Runtime Saver" now saves the index of the node for prefab object (instead of plain path) to better find the target object after exit play mode
2.  Add: "Runtime Saver" now fallback searching the scene's prefabs for the target object if the target can not be found (because of rename, hierarchy changes etc) after exit play mode
3.  Add: `SliderHandle` scene handle to edit for number / vector types in distance. Useful as a ruler.

## 5.17.5 ##

Fix: Dependency error [#393](https://github.com/TylerTemp/SaintsField/issues/393)

## 5.17.3 ##

1.  Fix: Align logic of field button with `Button`
2.  Add: `OnEvent` and `OnButtonClick` now has a UI so you can see where it's been bind, and shows error if the bind failed
3.  Fix: `OnButtonClick` cloud not upwalk/downwalk when `buttonTarget` is a relative path

## 5.17.2 ##

1.  Add: "Runtime Saver" now can save new added component
2.  Add: "Runtime Saver" now can save if a component need to remove by right click
3.  Fix: "Runtime Saver" now can find a prefab that is already placed in a scene

## 5.17.1 ##

1.  Fix: "Runtime Saver" didn't write the change to disk, and lost them when restart Unity
2.  Fix: "Runtime Saver" cloud not write back changes if the target is a scene which are closed when entered editor mode
3.  Change: `DOTween` support is now disabled by default as `DOTween` refuses to provide a legal `asmdef`, which can break this package. You can follow the setup guild by clicking "Window" - "Saints Field" - "Enable DOTween Support"

## 5.17.0 ##

1.  Add `PrimitiveBoundsHandle` to draw & change rect/bounds types
2.  Add `RotationHandle` to draw & change `quaternion`, `vector3`, or a roration of an object
2.  Add `ScaleHandle` to draw & change vector value, number value, or a scale of an object

## 5.16.0 ##

Add: `RadiusHandle` to adjust a radius in the scene. Support setting parent, offset, and colors.

## 5.15.2 ##

`AssetPreview` now support interact if the target is a 3D model, materal etc.

## 5.15.1 ##

1.  `MinValue`/`MaxValue` now support all number types (previously only int/float)
2.  `MinValue`/`MaxValue` now support all combo number types

**number types**

*   `int`, `uint`, `sbyte`, `byte`, `short`, `ushort`,
*   `long`, `ulong`
*   `float`, `double`
*   `decimal`

**combo types**

*   `Vector2`, `Vector2Int`, `Vector3`, `Vector3Int`, `Vector4`
*   `Quaternion`
*   `Color`, `Color32`
*   `Rect`, `RectInt`
*   `Bounds`, `BoundsInt`
*   Custom type which has `x`, `y`, `z`, `w` properties, and they are all number types

## 5.15.0 ##

1.  Add: Support for `Unity.Mathematics` package, you can now use `ShowInInspector`/`Button` to display/edit an `bool4` (and more) types in inspector ~~to play tic-tac-toc~~
2.  Unity Fix: Unity forget to make a drawer for `Unity.Mathematics.half`. It's now handled by SaintsField
3.  Fix: `ShowInInspector` no longer shows a dropdown field when no other options avaliable for the target general class/struct
4.  Fix: `Button` with `IEnumerator` type didn't show errors when any error happens
5.  Add: `Button` with `IEnumerator`, if none finished successfully, an error icon will show; if some finished successfully (and some failed), a warning icon will show with error messages below. Otherwise shows a success icon.

## 5.14.4 ##

1.  Improve: `ShowInInspector` better UI for general class/struct
2.  Improve: `ReferencePicker` now can handle more cases when copying data from one type to another

## 5.14.3 ##

1.  Add: `EndText` add `show` parameters to controll it's shown or not [#390](https://github.com/TylerTemp/SaintsField/issues/390)
2.  Fix: `Button` did not hide the termination button when all `ienumerator`-s finished
3.  Fix: `ShowInInspector` could not expand a self-referenced (loop-referenced) data

## 5.14.2 ##

1.  Fix: `ParticlePlay` now plays correctly with "Auto Random Seed"
2.  Add: `ParticlePlay` in play mode now can correctly reflect it's runtime playing status
3.  Fix: `InfoBox`-`show` callback now support upwalk/downwalk

## 5.14.1 ##

1.  Runtime Saver no longer requires SaintsEditor
2.  Fix: Component Header failed to display icon on first domain reload
3.  Runtime Saver icon now has feedback after clicking

## 5.14.0 ##

Add: You can now save component's value when play. after click the "save" icon, the data will be saved to object once you exit the play mode.

Note: This feature might have issues. Please report if you face any.

## 5.13.10 ##

1.  Fix: `SortingLayer` for integer should use id instead of value.
2.  Add: `SortingLayer` now support auto validator.
3.  Add: New parameter `bool noFold=false` for `EnumToggleButtons` and `ValueButtons` so they will always expaned

## 5.13.9 ##

Fix: The callback might get an old (not up to date) value when manually assign a serializable class value [#387](https://github.com/TylerTemp/SaintsField/issues/387)

## 5.13.8 ##

1.  Fix: inline buttons gave error when no label is passed [#386](https://github.com/TylerTemp/SaintsField/issues/386)
2.  Improve: multiline tabs/buttons can not arrange the space better

## 5.13.7 ##

1.  Fix: Enum selector didn't refresh the target and got wrong displayed label in EditorWindow case [#379](https://github.com/TylerTemp/SaintsField/issues/379)
2.  Improve: Better menu order, and change `SaintsField` to `Saints Field` in menu
3.  Oh, by the way, "Component Header" is supported by [SaintsHierarchy](https://github.com/TylerTemp/SaintsHierarchy). You can use both/either `HierarchyDraw`/`HierarchyLeftDraw` and `HeaderDraw`/`HeaderLeftDraw` with either type (type from SaintsField or SaintsHierarchy), and it will appear on the target places.

## 5.13.6 ##

1.  Add: `AboveButton`/`BelowButton`/`PostFieldButton` now can show return result, has loading indicator just like `Button`
2.  Fix: `GetByXPath` now search possible types for `GetComponent`, support sub-types, interfaces [#385](https://github.com/TylerTemp/SaintsField/issues/385)
3.  Fix: `SortingLayer` now work with `ShowInInspector` and `Button`-s

## 5.13.5 ##

1.  Fix: Code parser custom path was not used correctly on load.
2.  Add: `Button` now can display the error message if any error happens. This works for both normal method and `IEnumerator` method.
3.  Add: `Button` with `IEnumerator` now can be manually terminated when it's finished yet.
4.  Fix: `SaintsSerialized` might failed to deserialize the collection type data and resulted in empty data.

## 5.13.3 ##

1.  Reversed: Move type of `SaintsFieldConfig` from `ScriptableSingleton` back to `ScriptableObject` as in some cases Unity will try to create `Attribute` on load time when `ScriptableSingleton` can not be deserialized at all, and crashes the editor. [#222](https://github.com/TylerTemp/SaintsField/issues/222)
2.  Fix: `Table` foldout did not have a context menu
3.  Improve: Better box margin for `LayoutSystem` [#366](https://github.com/TylerTemp/SaintsField/issues/366)

## 5.13.2 ##

1.  Fix: `ResourcePath` now has the correct right-click context menu
2.  Fix: `ResourceFolder`/`AssetFolder` now supports dragging a folder directly on the field
3.  Fix: `ResourceFolder`/`AssetFolder` now gives an error if the resource path does not exist
4.  Add: `ResourceFolder`/`AssetFolder` is now supported in "Auto Validator"
5.  Add: Support `decimal` type in "Extended Serialization", you can now directly serialize a decimal type with `SaintsSerialized`
6.  Add: `ShowInInspector` now can display/edit `decimal` type

## 5.13.1 ##

1.  Improve: `Button` now display a success or failed icon depending on the result of the calling function
2.  Improve: `Button` now support `WaitForSeconds`, `WaitUtil` etc. and `AsyncOperation`, and will give a progress bar when possible

## 5.13.0 ##

1.  Fix: Code parser custom path was not used by field comparer.
2.  Add: `SaintsDecimal` type for `decimal` serialization.

## 5.12.5 ##

1.  Fix: `SaintsRow` did not work with `OnValueChanged`
2.  Fix: `SaintsEditor` field order cache didn't get updated when the target script changed
3.  Fix: `InfoBox` `<field/>` tag not get updated, and did not work with non serialized fields/properties
4.  Add: You can now set code parser's save folder in `SaintsConfig`, fix [#372](https://github.com/TylerTemp/SaintsField/issues/372)
5.  Fix: `NavMeshAreaMask` gave an error on integer type [#376](https://github.com/TylerTemp/SaintsField/issues/376)

## 5.12.4 ##

1.  Fix: `AdvancedDropdownList.AddByNames` got `InvalidOperationException` [#375](https://github.com/TylerTemp/SaintsField/issues/375)
2.  Improve: Cache SaintsEditor field order result with corssing domain reload for a bit better performance
3.  Add: Support [`SaintsBuild`](https://github.com/TylerTemp/SaintsBuild) information for auto restored assets.
4.  Change: Move menu from `Window/Saints` to `Tools/SaintsField`
5.  Fix: Unity 6.5 API changes by [@nnra6864](https://github.com/nnra6864) in [#374](https://github.com/TylerTemp/SaintsField/pull/374)

## 5.12.1 ##

1.  Fix: context menu in old unity did not show correctly, context menu for SaintsArray/SaintsList did not show
2.  Fix: new gameobjects being spawned whenever a property is reset [@peterdwdawe](https://github.com/peterdwdawe), [PR#371](https://github.com/TylerTemp/SaintsField/pull/371)
3.  Add: `ResizableTextArea` support `ShowInInspector` and `Button`
4.  Fix: reset context menu shows uppercase if a variable name starts with `_`, remove the `k__BackingField` information.

About this version:

The "Downpour" system is still WIP. My personal test seems the change does not affect other functions so I'm removing the "preview" tag.

## 5.12.0-preview.0 ##

1.  Fix: USS warning [#369](https://github.com/TylerTemp/SaintsField/issues/369)
2.  Fix: URP IMGUI editor rendering flicking on slider [#364](https://github.com/TylerTemp/SaintsField/pull/364)
3.  Improve: Cache SaintsEditor field order result for a bit better performance

About this preview:

This preview contains a new system called "downpour", with `ValueAttribute` which allows inject attribute for nested types like `SaintsArray`.

This feature is still experimental and will not be documented ATM.

As this release contains core code changes for rendering, it might break the rendering flow. Upgrade with cation.

## 5.11.4 ##

1.  Fix: Prefab view dropdown(advanceddropdwn/treedropdown) in inspector failed on second selection [#367](https://github.com/TylerTemp/SaintsField/issues/367)
2.  Fix: `SaintsEditor` might get incorrect field order since version 5.11.3

## 5.11.3 ##

1.  Fix: Fixed extremely high GC alloc. Parallelized heavy sorting. [#365](https://github.com/TylerTemp/SaintsField/pull/365) by [@ZeroIQGames](https://github.com/ZeroIQGames)
2.  Fix: `AboveImage`/`BelowImage` can correctly display a multiple sprite.
3.  Fix: URP editor now display the correct order after draging the rendering list.

## 5.11.2 ##

1.  Fix: dropdown button for URP editor now can detect `SupportedOnRendererAttribute` and allows for inherented from `SaintsScriptableRendererData`. Fix URP editor title text overflow when it's too long. Fix IMGUI based editor can not be saved under URP editor. [#363](https://github.com/TylerTemp/SaintsField/issues/363)
2.  Add a warning for Unity 6000+ about building support [#362](https://github.com/TylerTemp/SaintsField/issues/362)

## 5.11.0 ##

1.  Add: `CustomContextMenu`, `FieldCustomContextMenu` for right click context menu.
2.  Improve: `LocalizedStringPicker` no longer render the whole translated text. (You can still do a full text search.)

## 5.10.1 ##

1.  Fix: Unity below 2023.2 gave warning on serialized field
2.  Change: `LocalizedStringPicker` now support translated content search, and now uses `TreeDropdown`
3.  Change: `Dropdown` no longer watch space bar as select, because some IM uses space bar to select the input charactor

## 5.10.0 ##

> [!CAUTION]
> Contains Breaking Changes

1.  Add: `SaintsDictionary` old version migration [#361](https://github.com/TylerTemp/SaintsField/issues/361)
2.  Improve: Better look of tree dropdown
3.  Add: `Copy` right click menu for `ShowInInspector`
4.  Fix: `[Searchable]` gave error when click
5.  **Breaking Changes**: Make `TreeDropdown` the major dropdown:

Old Name | New Name
---------|----------
`TreeDropdown` | `Dropdown`
`Dropdown` | `MenuDropdown`
`OptionsDropdown` | `AdvancedOptionsDropdown`
`PairsDropdown` | `AdvancedPairsTreeDropdown`
`OptionsTreeDropdown` | `OptionsDropdown`
`PairsTreeDropdown` | `PairsDropdown`

Name (Deprecated) | Alias Of
------------------|--------------
`TreeDropdown` | `Dropdown`
`OptionsTreeDropdown` | `OptionsDropdown`
`PairsTreeDropdown` | `PairsDropdown`

## 5.9.0 ##

1.  **Breaking Changes**: Remove `DOTweenPlayStart`/`DOTweenPlayEnd` due to the complexity them introduce.
2.  Fix: `DOTweenPlay` did not work.

## 5.8.9 ##

Fix: some field might not get rendered if it uses relative path binding internally (e.g. `Physics LowLevel Settings 2D`)

## 5.8.8 ##

1.  Fix: enum underlying of non-int (byte, short, uint etc) did not work [#359](https://github.com/TylerTemp/SaintsField/issues/359)
2.  Fix: `SaintsEditorWindow` displays an unwanted field
3.  Fix: Incorrect URP version checker which gives an error on URP 17.0.x [#360](https://github.com/TylerTemp/SaintsField/issues/360)

## 5.8.7 ##

1.  Add: Support URP `UniversalRendererData` editor
2.  Fix: Fields in `SaintsUniversalRendererData`, `SaintsScriptableRendererData` can now be rendered correctly
3.  Add: you can now use `SaintsEditorCore` to integerate `SaintsEditor` with other Editor plugin

## 5.8.4 ##

1.  Fix: `Searchable` rendered twice
2.  Add: config to display `Searchable` to all inspector. Default is on.
3.  Add: Support for ScriptableRendererData [#356](https://github.com/TylerTemp/SaintsField/issues/356)
4.  Fix: `SaintsEvent` error when UI Toolkit clone elements in Unity 6k.3, fix error when try to remove on empty list [#357](https://github.com/TylerTemp/SaintsField/issues/357)
5.  Improve: `SaintsEvent` dropdown now uses `TreeDropdown`

## 5.8.3 ##

1.  Fix: Auto Validator gives error on a field
2.  Fix: layout system on horizontal now calculate width better, fix the issue that some elements might take all space
3.  Fix: Value Buttons didn't re-calculate layout when width changes
4.  Improve: layout system now support tags (color, icon etc.) for boxed group (tabs, titleBoxed, foldout etc.)

## 5.8.2 ##

Fix: `SaintsDictionary` failed to deserialize data in build when instantiate a prefab [#355](https://github.com/TylerTemp/SaintsField/issues/355)

## 5.8.1 ##

1.  Fix: incorrect GC alloc in Custom editor window [#354](https://github.com/TylerTemp/SaintsField/issues/354)
2.  Improve: Tabs in layout system now can break lines if there are way too many tabs
3.  Fix: `ShowInInspector` for property tried to invoke a `OnValueChanged` even there is not one

## 5.8.0 ##

1.  Fix: layout system can not detect field order inside a general struct/class
2.  Change: layout system no longer requires `Microsoft.CodeAnalysis.CSharp`. You can safely uninstall it from Package Manager

## 5.7.9 ##

1.  Fix `RichText` did not work with `<field.subField/>`
2.  Fix `AboveText`, `BelowText` did not update with `<field/>` tag
3.  Add: static callback now support nested type finding
4.  Change: `PlayEnableIf`/`PlayaDisableIf` now is `EnableIf`/`DisableIf`. And the original ones are now `FieldEnableIf`/`FieldDisableIf`
5.  Fix: `ShowIf`/`HideIf`/`EnableIf`/`DisableIf` now gives an error box if the callback have errors
6.  Fix: `ShowInInspector` for struct/class, switching type did not clean the old fields
7.  Add: `OnValueChanged` now works with `ShowInInspector`

## 5.7.8 ##

Fix: `ListView` & `ReferencePicker` property tracker clean-up so it does not give error now [#352](https://github.com/TylerTemp/SaintsField/issues/352)

## 5.7.7 ##

Fix: `ReferencePicker` did not update its label, and did not update the foldout icon accordingly

## 5.7.6 ##

Fix: `ShowInInspector` inside `struct` can not read a real-time but cached value [#240](https://github.com/TylerTemp/SaintsField/issues/240)

## 5.7.5 ##

1.  Fix: `OnValueChanged`, `Button` (including inline buttons) could not in-place change a struct's value inside an array/list
2.  Fix: `LabelText` now can read real-time value inside a struct
3.  Improve: `ValueButtons`, `EnumToggleButtons` now center the label on the button

## 5.7.4 ##

1.  Change: `Button` no longer use `MeansImplicitUse`. Add `SAINTSFIELD_IMPLICIT_USE` macro instead.
2.  Fix: `OnValueChanged`, `Button` (including inline buttons) now can in-place change a struct's value [#240](https://github.com/TylerTemp/SaintsField/issues/240), [#287](https://github.com/TylerTemp/SaintsField/issues/287)

## 5.7.3 ##

1.  Fix: `FieldAboveText`/`FieldBelowText` can not find a dynamic text member
2.  Add: `TreeDropdown` now works with `ShowInInspector`

## 5.7.2 ##

1.  Add: `Reset Field` context menu to reset a field to default value
2.  Fix: Dropdown compact mode might not merge some empty pages
3.  Fix: `TreeDropdown` text overlap when the text is long
4.  Add: `GUIColor` now works with `ShowInInspector`, `Button`, `InfoBox` etc.
5.  Add: When first install, the config file will be created, and the setup window will pop up
6.  Add: If no `com.unity.nuget.newtonsoft-json` installed, the setup window can now help you install it automatically

## 5.6.2 ##

1.  Fix: for Extended Serialization, `interface` could not switch from object mode to Unity Object mode
2.  Fix: for Extended Serialization, `interface` now works with `OnValueChanged`
3.  Improve: Extended Serialization now can detect types better
4.  Fix: for Extended Serialization, when editing in inspector, plus button for `Dictionary`, `HashSet` might not work
5.  Fix: In some rare edge condition, `ValueButton` could not properly render in inspector
6.  Improve: When click the `Now` button in `DateTime`, set datetime to now if the date is zero
7.  Fix: `DateTime`, `TimeSpan` drawer might get overflow in some narrow inspector window
8.  Fix: for Extended Serialization, the `Dictionary`, `HashSet` and the array/list version of them is null rather than an empty instance when attach that component to a `gameObject`
9.  Add: `SaintsEvent` installer in setup window

Extended Serialization experiment tag is now removed.

## 5.6.1 ##

1.  Fix: For Extended Serialization, `enum`, `DateTime`, `TimeSpan`, `Guid` now works with `OnValueChanged`
2.  Fix: `OnValueChanged` might gives incorrect callback value for SaintsField wrapped types

## 5.6.0 ##

1.  Add: `FindObjectsByType` to replace `GetComponentInScene`. (You can still use the old name) Add `GetInScene` which by default include inactive objects.
2.  Add: `GetInSiblings` to get sibling objects
3.  Rename asmdef. (Unity by default uses GUID for asmdef reference. This change should not impact your current work unless you manually turned it off)
4.  Fix: `Separator` title color didn't change when it's not a callback
5.  Fix: `ShowInInspector` method parameters renderer used a horizental style rendering
6.  Fix: `ShowInInspector` did not update value if it's a class/struct after first rendering
7.  Fix: `AxisInput` shown duplicated options in dropdown
8.  Fix: `ValueButton` might shown an incorrect expanding button with nothing else until you click it
9.  Add: `PropRange`, `MinMaxSlider` etc now support function parameters decoration for `Button`, `ShowInInspector`

## 5.5.5 ##

1.  Fix: `ResizeableTextArea` did not work with `OnValueChanged`
2.  Add: `ResizeableTextArea` now works with `ShowInInspector`
3.  Add: You can now config in `Edit` - `Project Settings` - `SaintsField` to tweak configs
4.  Add: Config now have a override toggle to allow you not to override the default settings
5.  Fix: `ShowInInspector` for enum flags now display multiple bits name instead of all the toggled names to match the behavor of Unity
6.  Fix: right click menu fallback error on Unity 6k.3

## 5.5.4 ##

1.  Add: `[OnValueChanged]` now response to array/list size changes if you have `SaintsEditor` enabled. `[OnArraySizeChanged]` is now deprecated.
2.  Add: `OnValueChanged`, `Button`-s etc now works with method overloading, and will find the first matched method possible.
3.  Add: All the callback now support up-walk with syntax `../MyCallback`
4.  Fix: `ListDrawerSettings` now can remember it's foldout status
5.  Fix: if a list is expanded, fix `RichLabel` changes the first element label instead of list itself
6.  Add: `Window` - `Saints` - `EColor Preview` to view all the pre-set colors

## 5.5.3 ##

Fix Extended Serialization for OSX

## 5.5.2 ##

1.  Fix: Compile error in installer panel when no `Newtonsoft.Json` installed
2.  Add: icon from `ShaderParam`, `AnimatorState`
3.  Improve: `AnimatorState` now uses `TreeView` to render
4.  Improve: Code Analysis is now default enabled if you have `org.nuget.microsoft.codeanalysis.csharp` installed

## 5.5.1 ##

1.  Fix: `EnumToggleButtons`, `ValueButtons` & `Spine*` related attributes did not trigger `OnValueChanged`
2.  Fix: `ResizableTextArea` right padding off-screen
3.  Add: `AboveText`/`BelowText` add `leftPadding`, `rightPadding`, and default left 4px padding to align with other fields
4.  Add: Add a panel to auto install code analysis
5.  Document: Add instruction of custom `SaintsEditor`

## 5.5.0 ##

1.  Fix: When using `InspectorName` with `enum` type, the search box now support search the original enum name (previously only `InspectorName` value)
2.  Improve: `AddressableScene`, `SpineAttachmentPicker` now uses `TreeDropdown` as the picker
3.  Add: Spine pickers. Now all Spine default picker has an adapted version. New added:
   *   `SpineBonePicker`
   *   `SpineEventPicker`
   *   `SpineIkConstraintPicker`
   *   `SpinePathConstraintPicker`
   *   `SpineTransformConstraintPicker`

## 5.4.9 ##

1.  Fix: `SaintsEditor` failed to inject the component header functions
2.  Add: `Separator`, `BelowSeparator`, `BelowText` now can be used on a class/struct directly.

## 5.4.8 ##

1.  Improve: `EnumToggleButtons` now uses the same style of `ValueButtons` for a better visual present
2.  Add: `TypeReference` now add a `string defultSearch = ""` parameter to input a default search string when opening up the popup [#340](https://github.com/TylerTemp/SaintsField/issues/340)
3.  Fix: code compile error when `SAINTS_CODE_ANALYSIS` is disabled [#345](https://github.com/TylerTemp/SaintsField/issues/345)
4.  Add: `ValueButtons` now works with `ShowInInspector`
5.  Fix: `ValueButtons` now update it's display if the value is externally edited

## 5.4.7 ##

1.  Add: `TreeDropdown` now has an indent guild for readability
2.  Add: `TypeReference` now uses `TreeDropdown`, for a much faster rendering.
3.  Add: `TypeReference` now show the "visible"/"internal" category if you have `AllowInternal` set
4.  Change: `EType.GroupAssembly` & `EType.GroupNameSpace` is now deprecated and is always on in flavor of `TreeDropdown` drawer
5.  Fix: rich label might give an incorrect `</color (trash text)>` tag
6.  Fix: `TreeDropdown` foldout label didn't use rich text drawer

## 5.4.6 ##

1.  Fix: For `SaintsDictionary`, `SaintsHashSet` etc., if the element is obviously `UnityEngine.Object`, now the switch button for `reference type` is removed.
2.  Fix: `RectOffset` field gave an error when adding a new component
3.  Fix: For `SaintsDictionary`, `SaintsHashSet` etc., they incorrectly decided the wrap type as special serialization type.

## 5.4.5 ##

1.  Improve: `MinValue` & `MaxValue` now behaves more naturally if you use both attributes together
2.  Fix: `MinMaxSlider` did not check the callback boundary automaticlly when edited (used to require a ctrl/cmd+s)
3.  Fix: `Table` incorrect indent
4.  Fix: Serialized Data might incorrectly read `null` value when `Instantiate` a prefab

## 5.4.3 ##

1.  Add: `[SaintsDictionary]` now works with `ShowInInspector`
2.  Fix: `SaintsDictionary` the input element was a bit out of area
3.  Fix: `ListDrawerSettings` in `ShowInInspector`, the searching function was not case-insensetive
4.  Fix: `SaintsDictionary` failed to take an initial value if you create one at runtime

## 5.4.2 ##

1.  Fix: `PositionHandle` now use editor's "Tool Handle Rotation" value [#332](https://github.com/TylerTemp/SaintsField/discussions/332)
2.  Fix: handles not using `space` when it's a callback
3.  Fix: `ShowInInspector` with list/array now finally have the size input which has been missing for, decades...
4.  Add: `ShowInInspector` now works with `ListDrawerSettings`

## 5.4.1 ##

1.  Fix: `Expandable` foldout icon incorrect status
2.  Fix: `SaintsEditorWindow` failed to use code analysis Utils to get a correct order
3.  Add: You can use `../` to walk upward to get a callback/property for dropdowns [#336](https://github.com/TylerTemp/SaintsField/discussions/336)

## 5.4.0 ##

1.  Add: `HashSet` now supported in "Extended Serialization"
2.  Add: `AdvancedDropdown`/`TreeDropdown` now merge empty paging to a compact mode
3.  Add: `ValueButtons`, `OptionsValueButtons`, `PairsValueButtons` to pick a value directly from the field buttons
4.  Fix: When ordering fields, using the first name matched method order when all the method's matching failed
5.  Fix: `InfoBox`, `Separator` not work on a bare method (no `ShowInInspector`, no `Button`)

## 5.3.5 ##

1.  Fix: fix a bug that block the building
2.  Fix: fix multiple attributes that does not work with (or get called on inspecting) `OnValueChanged`:
    *   `DateTime`
    *   `TimeSpan`
    *   `Layer`
    *   `SortingLayer`
    *   `Guid`
    *   `Tag`
    *   `InputAxis`
    *   `ShaderParam`
    *   `ShaderKeyword`
    *   `Rate`
    *   `PropRange`
    *   `MinMaxSlider`
    *   `ProgressBar`
    *   `AnimParams`
    *   `AnimState`
    *   `CurveRange`
3.  Add: `ShowInInspector` now works with `CurveRange`
4.  Add: `OnValueChanged` now support static method calling, syntax example: `[OnValueChanged(":Debug.Log")]`

## 5.3.4 ##

1.  Fix: `ShowInInspector` show empty label.
2.  Add: `ShowInInspector` now works with `AnimatorParams`, `AnimatorState`

## 5.3.2 ##

1.  Add: `ShowInInspector` now works with `MinMaxSlider`, `ProgressBar`, `LabelText`
2.  Breaking Changes: argument `free` from `MinMaxSlider` is now removed for the sake of complexity
3.  Fix: `LabelText` now work like the old `RichLabel`, the `<label/>`, `<field/>` now works as expected
4.  Add: more colors for `EColor`

## 5.3.1 ##

1.  Fix: `TreeDropdown` search bar now pinned on the top
2.  Fix: `TreeDropdown` did not scroll to current selected value if the list is long
3.  `PropRange` now supports `uint`, `short`, `ushort`, `byte`, `sbyte`, `long`, `ulong`
4.  Add: `ShowInInspector` now works with `ShaderParam`, `ShaderKeyword`, `Rate`, `PropRange`

## 5.3.0 ##

1.  You can now serialize a `Guid` type directly using "Extended Serialization"
2.  You can now use `[Guid]` on `string` to pick a guid
3.  `ShowInInspector` now shows the correct `Guid` type
4.  `ShowInInspector` now can work with `[Guid]` of a string type
5.  Fix `SaintsDictionary` drop element gives cast error [#338](https://github.com/TylerTemp/SaintsField/issues/338)

## 5.2.1 ##

1.  Fix compile error for Unity 6.0 & Unity 6.1
2.  Reduce conditional field poping [#302](https://github.com/TylerTemp/SaintsField/issues/302)

## 5.2.0 ##

1.  **CRITICAL**: Fix dictionary serializtion theard might read un-allocated data and crash the game when boot
2.  Add `SceneReference` to save scene asset GUID, and then visit the path & index of the scene
3.  When using `[Scene]`, if the target is not in the build list or is disabled, now it'll give a button to fix it

## 5.1.0 ##

1.  `Layer` now support `LayerMask` type to pick a single layer
2.  `Layer` now support for `ShowInInspector` to show or edit a `string`/`int`/`LayerMask` field
3.  `ShowInInspector` now use default drawer for `LayerMask` field

## 4.40.2 ##

`SaintsEvent` now gray out the arguements that can not be assigned

## 4.39.0 ##

1.  `Dictionary` is now supported directly by using extended serialization
2.  Fix `SaintsDictionary` didn't reflect the edited value var inspector until a domain reload or play mode changed
3.  Fix `SaintsDictionary` not work inside array/list
4.  If a field is not supported by extended serialization, Unity's default behavior will be the fallback
5.  Fix extended serialization not support generic types

## 4.38.0 ##

1.  `SaintsHashSet<>` now support `interface` type & `abstract` type directly
2.  If you want to enforce a `SerializedReference` type, use `ReferenceHashSet<>`

## 4.37.1 ##

1.  Fix `SaintsDictionary` might failed on deserialization and result in an empty dictionary
2.  Fix `LayoutEnd` attribute get ignore if it's used on a bare function or `event` keyword
3.  Fix `SaintsDictionary` falling-back to IMGUI drawer get extra field displayed

## 4.37.0 ##

1.  `SaintsDictionary<,>` now support `interface` type & `abstract` type directly
2.  Add `[KeyAttribute(type, arguments...)]` and `[ValueAttribute(type, arguments...)]` to inject attributes to key/value for `SaintsDictionary<,>`

## 4.36.0 ##

1.  You can now directly serialize an interface field with extended serialization.
2.  Fix `EnumToggleButtons` expand issue in extended serialization.

## 4.35.0 ##

1.  `SaintsInterface<>` now support serializable class/struct, together with unity object. [#275](https://github.com/TylerTemp/SaintsField/issues/275)
2.  Improve the look of `ReferencePicker`

## 4.34.0 ##

1.  UI Toolkit: Add `TimeSpan` for "Extended Serialization". You can now serialize a `TimeSpan` field/property.
2.  UI Toolkit: Add `[TimeSpan]` attribute to allow you pick a datetime using `long` type
3.  UI Toolkit: Add `[ShowInInspector][TimeSpan]` for `long` to allow showing a `long` value as a `TimeSpan`

## 4.33.1 ##

1.  UI Toolkit: Add `DateTime` for "Extended Serialization". You can now serialize a `DateTime` field/property.
2.  UI Toolkit: Add `[DateTime]` attribute to allow you pick a datetime using `long` type
3.  UI Toolkit: Fix `ShowInInspector` can not show a `DateTime` type
4.  UI Toolkit: Add `[ShowInInspector][DateTime]` for `long` to allow showing a `long` value as a `DateTime`
5.  Improve the document for installing `Microsoft.CodeAnalysis.CSharp`

Since this version, IMGUI support is now deprecated.

## 4.32.7 ##

1.  UI Toolkit: Fix `[TypeReference]` get shadowed by other attributes [#319](https://github.com/TylerTemp/SaintsField/issues/319)
2.  UI Toolkit: Fix `Table` nested class/struct incorrect indent

## 4.32.6 ##

1.  UI Toolkit: fix list-view not using `name` property if there is one
2.  UI Toolkit: fix list of serializable class/struct with `UnityEvent`, the `UnityEvent` didn't get rendered correctly

## 4.32.5 ##

1.  UI Toolkit: fix long/ulong non-flags enum picker failed to display a correct name
2.  UI Toolkit: fix conditional checker error if the target is not found
3.  UI Toolkit: fix list/array element incorrectly rendered the decorator attributes again

## 4.32.4 ##

For conditional checker (ShowIf, HideIf, RequiredIf), it'll try to obtain the serialized value first, to bypass Unity's limitation of `struct` value not refreshed.
This cover the 80% of the use case where you need to compare values using another serialized field/property inside a struct.

## 4.32.3 ##

1.  Fix an issue or field ordering with/without Code Analysis
2.  Fix the `Expand` inside a horizontal layout might get out of box

## 4.32.2 ##

1.  UI Toolkit: allow custom serialization for `long`/`ulong` enum type in struct/class [#289](https://github.com/TylerTemp/SaintsField/issues/289)
2.  Fix code analysis can not recognize if you write multiple field variable in one line [#308](https://github.com/TylerTemp/SaintsField/issues/308)
3.  IMGUI: fix auto validator won't open [#313](https://github.com/TylerTemp/SaintsField/issues/313)
4.  IMGUI: fix incorrect ShowIf/HideIf height and display logic [#309](https://github.com/TylerTemp/SaintsField/issues/309)
5.  Fix dll lfs [#310](https://github.com/TylerTemp/SaintsField/issues/310)

## 4.32.1 ##

1.  UI Toolkit: `long`/`ulong` enum type now support:
    *   works with other attributes now
    *   list now have a item count like a normal list
    *   right click context menu now works
    *   prefab changing indicator is working now
2.  Fix code analysis not parsing marcos in source code
3.  Code analysis now skip targets which are not in `Assets` folder

## 4.32.0 ##

**WE ARE FINALLY HERE!** Again...

UI Toolkit: You can now serialize a long/ulong type of `enum`, which is not supported by Unity. Please read "Extended Serialization" section for more info.
## 4.31.0 ##

**WE ARE FINALLY HERE!**

If the project has `Microsoft.CodeAnalysis.CSharp`, use it to ensure the fields (properties, methods)' order as defined in code. This can greatly reduce the confusion when you have a mixed order of fields/properties/methods with `LayoutStart`

## 4.30.3 ##

1.  UI Toolkit: fix `Button` return value duplicated rendering when nested with list - struct - list - struct
2.  UI Toolkit: fix `Button` didn't show the returned value if the function has no parameters
3.  IMGUI: fix auto getters error when an element is removed from list [#304](https://github.com/TylerTemp/SaintsField/issues/304)

## 4.30.2 ##

1.  UI Toolkit: fix label in wrong location for `enum` type [#298](https://github.com/TylerTemp/SaintsField/issues/298)
2.  IMGUI: fix `Expandable` can not process when target is `null` [#297](https://github.com/TylerTemp/SaintsField/issues/297)
3.  UI Toolkit: fix `ShowInInspector` display flags `enum` as normal enum
4.  UI Toolkit: fix `SaintsDictionary` failed to flatten if the target is a class/struct [#301](https://github.com/TylerTemp/SaintsField/issues/301)
5.  UI Toolkit: General improvements to the FlagsDropdownElement implementation to be closer to the Unity implementation for display by [@Zallist](https://github.com/Zallist) on [pr#299](https://github.com/TylerTemp/SaintsField/pull/299)
    *   fix: `FlagsDropdownElement` not showing the actual name for NOTHING or EVERYTHING set in the flags enum if set by the developer
    *   fix: `FlagsDropdownElement` should have a cap on its width via flexShrink
    *   fix: `FlagsDropdownElement` did not attempt to collapse down flags that were contained within higher flags (up,down,vertical,left,right,horizontal should be collapsed to just vertical,horizontal)
    *   fix: `FlagsDropdownElement` did not use a tooltip if everything got too long
    *   fix: `FlagsDropdownElement` did not showing EVERYTHING if the enum value was -1 since CachedValue was instantiated to -1, now it's a nullable int

## 4.30.1 ##

UI Toolkit: fix `enum` type label didn't take a new line in horizontal layout [#296](https://github.com/TylerTemp/SaintsField/issues/296)

**DONATION**

[bilemedimkq](https://github.com/bilemedimkq) made a donation for this project through [PayPal](https://www.paypal.com/donate/?hosted_button_id=B38BUN42VQ73N). Thank you so much!

## 4.30.0 ##

1.  UI Toolkit: `[SaintsDictionary]` add `keyWidth`, `valueWidth` to customize the width of key/value column
2.  UI Toolkit: `SaintsDictionary` & `Table` now saved the column width if you dragged it
3.  UI Toolkit: Add `AdvancedDropdown`, `TreeDropdown` displaying custom tags supported by SaintsField

## 4.28.0 ##

1.  UI Toolkit: `ShowInInspector` now support method
2.  UI Toolkit: `Button` now support method
3.  UI Toolkit: fix `ShowInInspector` didn't update the display if a struct/class field has a sub-field change

## 4.27.0 ##

> [!CAUTION]
> Contains **Breaking Changes**

This version merged `ShowIf`/`HideIf` into `PlayShowIf`/`PlayaHideIf`. Which means, now `ShowIf`/`HideIf` behaves the same like `OdinInspector`, `NaughtyAttributes` etc. It now works on collection types (array, list) as expected (previously it works on collection's elements, which might be confusing).

1.  **Breaking Changes**: make `ShowIf`/`HideIf` the same behavor as `PlayShowIf`, `PlayaHideIf`. If you get error that can not find `ShowIf`/`HideIf`, please add

    ```csharp
    using SaintsField.Playa;
    ```

    [#269](https://github.com/TylerTemp/SaintsField/issues/269)

2.  Add `GetMainCamera` as an alias of `[GetByXPath("scene:://@{GetComponent(Camera)}[@{tag} = 'MainCamera']")]`, to get the "MainCamera" tagged camera in the scene.
3.  IMGUI: Optimize auto getters ticking [#267](https://github.com/TylerTemp/SaintsField/issues/267)
4.  Change default `AssetPreview` align to `FieldStart` so it matchs the default behavior of `AboveImage`/`BelowImage`

## 4.26.0 ##

1.  `AboveImage`, `BelowImage` now support `./PATH` to find an image from hierarchy of current field's game object, and `/PATH` of current game object.
2.  UI Toolkit: fix serialzable struct/class gives error when select a target. Merged [#291](https://github.com/TylerTemp/SaintsField/pull/291) by [@viitana](https://github.com/viitana)
3.  Fix `[Expandable]` doesn't support multi selection [#284](https://github.com/TylerTemp/SaintsField/issues/284)

## 4.25.2 ##

1.  UI Toolkit: Fix `Required` not work
2.  UI Toolkit: Fix `SaintsRow` & `struct` with `SaintsEditor` incorrect width

## 4.25.1 ##

UI Toolkit: fix `TextArea` inside list/array not serialized [#286](https://github.com/TylerTemp/SaintsField/issues/286)

## 4.25.0 ##

UI Toolkit: Add `TreeDropdown`, `FlagsTreeDropdown`, `OptionsTreeDropdown`, `PairsTreeDropdown`

## 4.24.6 ##

1.  UI Toolkit: Improve `SaintsDictionary`, `Table`, `SaintsHashSet` UI to make it more like Unity's ListView
2.  UI Toolkit: use `LeftToggle` when using bool in `SaintsDictionary`, `Table`, `SaintsHashSet`, and Horizontal Layout
3.  UI Toolkit: fix Horizontal Layout broken label layout since 4.16.0

## 4.24.5 ##

UI Toolkit: Fix blue indicator for prefab modification not display in some property [#276](https://github.com/TylerTemp/SaintsField/issues/276)

## 4.24.4 ##

1.  UI Toolkit: Add blue indicator for prefab modification in:
    *   `AnimatorParam`
    *   `AddressableLable AddressableAddress CurveRange`
    *   `AddressableScene`
    *   `NavMeshArea`
    *   `NavMeshAreaMask`
    *   `SpineSkin`
    *   `SpineSlot`
    *   `SpineAttachment`

    Note: There are still some attributes that does not work with prefab's modification blue line. This is basiclly Unity's fault... Read more from [here](https://discussions.unity.com/t/writing-drawers-for-classes-with-properties-that-cant-be-bound/904711/2). There is solution that [should fix this](https://github.com/OscarAbraham/UITKEditorAid/tree/development), but that package seems not work (maybe my setup is wrong).
    I'm still trying to make this work for these attributes/types, but it'll need some time: `AdvancedDropdown`, `Dropdown`, `SaintsArray`, `SaintsList`, `SaintsDictionary`, `SaintsInterface`, `SaintsHashSet`, `ReferenceHashSet`, `TypeReference`, `SaintsEvent`, `FlagsDropdown`, `EnumToggleButtons`, `ResourcePath`, `ResourceFolder`, `AssetFolder`

2.  Fix: when editing a UI prefab, because Unity will add a "Context Canvas" above the root of the prefab, "Auto Getters" now will ignore that object.
3.  UI Toolkit: Fix right click context menu for `Spine` related attributes.

## 4.24.3 ##

1.  Fix `enum` of `byte` type gives error on picker [#278](https://github.com/TylerTemp/SaintsField/issues/278)
2.  Add blue indicator for prefab modification in:
    *   `Layer`
    *   `Scene`
    *   `SortingLayer`
    *   `Tag`
    *   `InputAxis`
    *   `ShaderParam`
    *   `ShaderKeyword`

## 4.24.2 ##

1.  UI Toolkit: Attempting to inherit the existing Unity context menu in nested classes when right-click on a field [#254](https://github.com/TylerTemp/SaintsField/issues/254)
2.  UI Toolkit: Fix `AdvancedDropdown` can not show the changed indicator (blue line on left) in prefab when edited. This also fixes enum dropdown if you have `SaintsEditor` enabled
3.  UI Toolkit: Fix `ResiableTextArea` label did not have a right-click context menu

## 4.24.0 ##

Add `OptionsDropdown` and `PairsDropdown`

## 4.23.0 ##

Introduce `SaintsEvent`. `SaintsEvent` is an alternative to Unity's `UnityEvent`. It's inspired by [UltEvents](https://assetstore.unity.com/packages/tools/gui/ultevents-111307) & [ExtEvents](https://github.com/SolidAlloy/ExtEvents)

## 4.22.2 ##

1.  UI Toolkit: Fix `Table` re-order function not working [#272](https://github.com/TylerTemp/SaintsField/issues/272)
2.  `TypeReference` add `string[] onlyAssemblies = null` and `string[] extraAssemblies = null`
3.  **Experimental**: UI Toolkit: Add `SaintsEvent` types:
    *   Not documented
    *   Requires [Unity Serialization](https://docs.unity3d.com/Packages/com.unity.serialization@3.0/manual/index.html) installed
    *   Don't use it in a production env. It still needs some work

## 4.22.1 ##

1.  Fix `<field />` not get updated in `ComponentHeader`  [#266](https://github.com/TylerTemp/SaintsField/issues/266)
2.  Fix `EnumToogleButtons` expanded button not get disabled with `DisableIf`/`EnableIf`/`ReadOnly`
3.  Add support for Unity's [`InspectorNameAttribute`](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/InspectorNameAttribute.html) for `enum` type
4.  IMGUI: fix `Table` foldout clicking on label didn't expand the field [#265](https://github.com/TylerTemp/SaintsField/issues/265)
E
## 4.22.0 ##

1.  Add `TypeReference` type to serialize a `System.Type`
2.  UI Toolkit: Fix data type in SaintsField with attributes will render the attributes twice
3.  UI Toolkit: `AdvancedDropdown` fix long text align, and now it hides the icon space if all items have no icon

## 4.21.1 ##

1.  Fix Header Drawers might read a disposed texture and give error [#255](https://github.com/TylerTemp/SaintsField/issues/255)
2.  UI Toolkit: fix drawer still trying to access a disposed property in `Button`
3.  UI Toolkit: fix `SaintsDictionary` can not hide a label if the target is drawn by an IMGUI component
4.  Add `HeaderButtonGhost` support for Unity < 2021.3 [#257](https://github.com/TylerTemp/SaintsField/issues/257)

## 4.21.0 ##

1.  UI Toolkit: Add `SaintsHashSet<T>` & `ReferenceHashSet<T>` data type as serializable `HashSet` [#251](https://github.com/TylerTemp/SaintsField/issues/251)
2.  Saints XPath now can compare `[@{myProp} = false]` if `myProp` is a bool type
3.  UI Toolkit: Fix `SaintsDictionary` paging button can not click

## 4.20.1 ##

Fix `ColorPalette` attribute arguments not working, fix its auto validatior.

## 4.20.0 ##

**Breaking Changes**: `ColorPalette` overhaul.

NOTE: if you're using the previous `ColorPalette`, you WILL lose this palette data.

`ColorPalette` now using a tag to mark every color. For UI Toolkit, it now also have a way much better UI for you to create palette with drag/drop support.

This version removes the `group` idea. A color is only marked with many tags. In the feature version, it'll have main tags for you to easily grouping them.

The search bar now also support `#RRGGBB` search. If you're using UI Toolkit, a nicely `TypeAhead` popup will show you the possible options.

## 4.19.1 ##

1.  Fix search function got `StackOverflow` when a target contains a looped-reference. [#250](https://github.com/TylerTemp/SaintsField/issues/250)
2.  Add `<index/>`, `<index=D4/>` tag for rich label. If the property is in a list/array, the coresponding index value will be used for this tag
3.  Add `{0:formatControl}` support for `<index/>` and `<field/>` tag like a Unity's standard `string.Format`. You can now even do weird shit like: `<field.subField=(--<color=red>{0}</color>--)/>` will be interpreted like `string.Format("(--<color=red>{0}</color>--)", this.subField)`.

## 4.19.0 ##

1.  You can now use `$:ClassName.CallbackName` or `$:ClassName.FieldName` to call a static/const value/method in most place like `ShowIf/HideIf`, `EnableIf/DisableIf`, `RequiredIf`, `BelowImage/AboveImage` etc.
2.  When a callback returns a `null` result, `AboveImage`, `BelowImage` now shows nothing, instead of giving an error notice.

## 4.18.1 ##

1.  `Handles` displays now can be toggled using right click context menu [#217](https://github.com/TylerTemp/SaintsField/issues/217)
2.  Fix some handles not displayed on list
3.  Add `dotted` for line, arrow type of handles
4.  Add `alpha` for handles' `eColor` color control
5.  Improved `ArrowHandleCap` with better scaling

## 4.18.0 ##

1.  Add `RequiredIf` for conditional required field; `EMode` supported
2.  Add Auto Validator for `OnEvent` & `OnButtonClick`
3.  Fix `Button` of `IEnumerator` won't hide the loading icon even the coroutine is done
4.  Fix Auto Validator won't check sub object of a prefab

## 4.17.0 ##

1.  Add `EMode.InstanceInScene`, `EMode.InstanceInPrefab`, `EMode.Regular`, `EMode.Variant`, `EMode.NonPrefabInstance` which can be used for `ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, and `Playa*` version of them.

    *   `EMode.InstanceInScene`: target is a prefab placed in a scene
    *   `EMode.InstanceInPrefab`: target is inside a prefab (but is not the top root of that prefab)
    *   `EMode.Regular`: target is at the top root of the prefab
    *   `EMode.Variant`: target is at the top root of the prefab, and is also a variant prefab
    *   `EMode.NonPrefabInstance`: target is not a prefab (but can be inside a prefab)
    *   `EMode.PrefabInstance` = `InstanceInPrefab | InstanceInScene`
    *   `EMode.PrefabAsset` = `Variant | Regular`

2.  Provide a workaround solution for [#240](https://github.com/TylerTemp/SaintsField/issues/240), for editing a field inside a serializable struct.

## 4.16.5 ##

If you have multiple targets selected, `AboveButton`, `BelowButton`, `PostFieldButton` can be triggered on all selected targets.

## 4.16.4 ##

1.  `ListDrawerSetting`, `Table`, `SaintsDictionary` search now support `SerializeReference` field search, and is case-insensitive.
2.  UI Toolkit: `SaintsDictionary` now support debounce search

## 4.16.3 ##

Fix project failed to compile due to code changed in SaintsDictionary

## 4.16.2 ##


1.  UI Toolkit: If you have multiple targets selected, `Button` can be triggered on all the targets. (NOTE: this does not work on `AboveButton`, `BelowButton`, `PostFieldButton` yet)
2.  Change the logic of `SaintsDictionary` to allow inherent
3.  Add constructor method for `SaintsList` & `SaintsArray` so they can be used more like a native array/list

## 4.16.1 ##

1.  UI Toolkit: `Searchable` now can search a field when you input a field name from code. In previous version it need to match the display name
2.  UI Toolkit: if you're using Unity 6k+, we now `Unbind` the element to stop the property tracking [#239](https://github.com/TylerTemp/SaintsField/issues/239)
3.  Fix `OnValueChanged` callback does not work when the target field is an `Enum` and the callback receives the corresponding type of `Enum`

## 4.16.0 ##

UI Toolkit: Add `Searchable` to search field name for MonoBehavior (Component) or ScriptableObject

## 4.15.1 ##

1.  UI Toolkit: fix `ShowInInspector` setting a list to `null` gave an error
2.  UI Toolkit: `ShowInInspector` now fold the struct/class by default. This is to avoid a looped references stack overflow rendering. The data will only be filled the first time you expand it.

    Some genius decide to use loop-referenced data in the game save data type. I can not tell them not to do so. No cap frfr.

## 4.15.0 ##

1.  UI Toolkit + IMGUI: Add `SceneViewPicker` to pick an object from the scene view into a field [#231](https://github.com/TylerTemp/SaintsField/issues/231)
2.  Improve the compatibility with Odin Inspector. Now most attributes can be used together with Odin Inspector.

## 4.14.0 ##

UI Toolkit: Add `TableHeaders` & `TableHeadersHide` to default show/hide table columns

## 4.13.5 ##

1.  UI Toolkit: fix unity might give an error when removing an element from list
2.  IMGUI: add right click context menu support for `Table` [#211](https://github.com/TylerTemp/SaintsField/issues/211)
3.  UI Toolkit: fix auto validator UI logic; add validation if an animator state has any `StateMachineBehaviour` scripts
4.  Auto Validator add button for quick adding Addressable scenes and assets

## 4.13.4 ##

1.  UI Toolkit: fix default item in object picker might give an error
2.  Fix `AdvancedDropdown` can not property handle rich tags because `/` is used as path separator

## 4.13.3 ##

1.  UI Toolkit: Fix `GetWwise` can not find `State`, `Switch`
2.  UI Toolkit: Fix `GetWwise` can not work with `IWrapProp` (`SaintsDictionary`)
3.  UI Toolkit: Fix some label issue when fallback to IMGUI drawer
4.  Change the behavior of auto getters when `ResignToNull` is on: it'll not try to reduce the size of the array
5.  UI Toolkit: Fix duplicated `ReferencePicker` when user already uses one [#237](https://github.com/TylerTemp/SaintsField/issues/237)

## 4.13.2 ##

Fix the way to get IMGUI fallback drawer height. This inflects both IMGUI, and UI Toolkit falling-back to IMGUI

## 4.13.1 ##

1.  UI Toolkit: fix `SaintsDictionary` enum dropdown didn't display the correct selected value [#236](https://github.com/TylerTemp/SaintsField/issues/236)
2.  Fix auto getter order checking issue in auto validator
3.  Auto validator now only check prefab & `ScriptableObject` for assets
4.  Add `Add Scenes In Build` & `Add All Assets` buttons in auto validator window for quick checking
5.  UI Toolkit: fix `bool` type display in horizontal layout

## 4.13.0 ##

1.  UI Toolkit: Add `GetWwise` to automatically get a Wwise object
2.  Fix a false array detection in SaintsEditor

## 4.12.0 ##

1.  Add `PlayaAboveRichLabel`/`PlayaBelowRichLabel` to draw a rich label above/below a field/method/property (including array/list)
2.  UI Toolkit: Allow `PlayaAboveRichLabel` & `PlayaInfoBox` be applied to a class/struct definition

## 4.11.0 ##

1.  Add `HeaderLabel` to draw a label in component header
2.  `Required` now check truly value for `I2.LocalizedString`
3.  Add customize `Required` message type [#234](https://github.com/TylerTemp/SaintsField/issues/234)
4.  Add `AddressableSubAssetRequired` to validate `subAsset` in types like `Addressable.AssetReferenceSprite`

## 4.10.0 ##

1.  Add `Component Header` related attributes. Now you can draw buttons, icons etc on the component header. [#154](https://github.com/TylerTemp/SaintsField/issues/154)
2.  UI Toolkit: `MinMaxSlider` friendly error if been used on wrong type [#232](https://github.com/TylerTemp/SaintsField/issues/232)
3.  UI Toolkit: `ShowInInspector` now shows an error box if the target attributes raises an error in its getter
4.  UI Toolkit: `ShowInInspector` now always update the sub-field value display if the target (e.g. a class) has sub-fields/properties
5.  UI Toolkit: if you have `SaintsEditor` enabled, a bare `[SerializedReference]` will automatically use `ReferencePicker` + `SaintsRow` drawer

## 4.9.0 ##

1.  UI Toolkit: if you have `SaintsEditor` enabled, `enum` will automatically use `AdvancedDropdown` drawer
2.  UI Toolkit: if you have `SaintsEditor` enabled, `enum` with `[Flags]` will automatically use `FlagsDropdown` drawer
3.  UI Toolkit: now you can use keyboard (up/down/left/right arrow, return key) to select an `AdvancedDropdown`
4.  UI Toolkit: fix custom picker when you have search in block view, arrow key gives error if the currently selected item is not in loaded results
5.  UI Toolkit: fix custom picker show placeholder information when the selected item has not appeared in loading results yet
6.  UI Toolkit: fix custom picker showing results that does not match the search when you start typing before the loading process finished
7.  UI Toolkit: fix `AdvancedDropdown` layout issue that an item can overlap a bit with the search box
8.  UI Toolkit: fix `AdvancedDropdown` didn't show the selected group when you backward a page
9.  If you use a low version of `.NET` which does not support `B`, `B8` formatting string, `RichLabel` can now property format it like `<field=B/>`, `<field=B16/>`

## 4.8.0 ##

1.  UI Toolkit: Add `TableHide` to exclude a field/column from `Table` [#225](https://github.com/TylerTemp/SaintsField/issues/225)
2.  Fix the error check in SpineAnimationPickerAttributeDrawerUIToolkit:UpdateDisplay for SkeletonData being null is backwards [#229](https://github.com/TylerTemp/SaintsField/issues/229)
3.  Fix (SpineAnimationPicker) skeletonTarget callbacks do not check for null prefabs or null instances [#230](https://github.com/TylerTemp/SaintsField/issues/230)

## 4.7.5 ##

1.  UI Toolkit: `ListDrawerSettings` now allow async search to avoid blocking the editor thread.
2.  Add constructor and Editor setter for `SaintsInterface` [#228](https://github.com/TylerTemp/SaintsField/issues/228)

## 4.7.4 ##

1.  UI Toolkit: Fix ReadOnly does not work with 3rd party & Unity default drawer [#227](https://github.com/TylerTemp/SaintsField/issues/227)
2.  UI Toolkit: Fix ReferencePicker dropdown appears in the wrong place [#226](https://github.com/TylerTemp/SaintsField/issues/226)
3.  UI Toolkit: Fix duplicated label shown in Table on every column [#224](https://github.com/TylerTemp/SaintsField/issues/224)

## 4.7.3 ##

1.  UI Toolkit: `FieldType`, `ResourcePath`, `RequireType` now use the new object picker for an async and fast experience
2.  UI Toolkit: fix native decorator header with no other attributes does not draw [#223](https://github.com/TylerTemp/SaintsField/issues/223)

## 4.7.2 ##

1.  UI Toolkit: auto getters now can use async resource loading instead of blocking the Unity Editor thread. The picker view will continuously add resources with a loading icon.
    It'll also cache the results instead of loading them again every time you open the picker.
2.  UI Toolkit: fix `SaintsInterface` cache refresh when project changed.
3.  UI Toolkit: fix `SaintsDictionary` object type can not display a correct label. [#220](https://github.com/TylerTemp/SaintsField/issues/220)
4.  UI Toolkit: fix `SaintsDictionary` value get drawn multiple times after dragging.
5.  UI Toolkit: workaround for a Unity bug that `AuxWindow` can not be properly closed (affected: `SaintsInterface` drawer, auto getter drawer)

## 4.7.1 ##

1.  UI Toolkit: `SaintsInterface` now will limit the scene object to current ones when in prefab:
    *   For prefab context/isolated editing, or prefab project inspecting, the scene object will only list the prefab itself or its children objects
    *   For prefab already instantiated in the scene hierarchy, the scene object will only list the scene objects that the instance in
2.  UI Toolkit: Optimize `SaintsInterface` drawer to allow async object loading & cached results. It no longer searches unnecessary resources. [#199](https://github.com/TylerTemp/SaintsField/issues/199)
3.  UI Toolkit: `SaintsInterface` will now display a loading icon if there are resources fetching
4.  UI Toolkit: `SaintsInterface` now allows keyboard arrow up/down key in list view, and keyboard arrow up/down/left/right key in block view to select objects

## 4.7.0 ##

**Breaking Changes**: inherent from `SaintsDictionaryBase` has been changed. Read the document in the `SaintsDictionary` section for more information

1.  `SaintsDictionary` now support list/array as value
2.  Change `SaintsList`, `SaintsArray` to `class` type so it can be null, just like `List<T>` and `Array`

## 4.6.4 ##

1.  UI Toolkit: Fix `double` & `float` editing round [#215](https://github.com/TylerTemp/SaintsField/issues/215)
2.  Fix error should be dismissed when user override the `Equal` method which raises an error
3.  UI Toolkit: Fix `ShowInInspector` an error when add element to a list/array
4.  UI Toolkit: `ShowInInspector` now only show `public` `instance` field to avoid loop calling
5.  UI Toolkit: Fix fallback drawer breaks `AYellowpaper.SerializedDictionary`
6.  UI Toolkit: Fix `WindowInlineEditor` not re-paint when target changed [#214](https://github.com/TylerTemp/SaintsField/issues/214)

## 4.6.3 ##

Fix broken auto getters since 4.6.2... (sad face)

## 4.6.2 ##

Fix auto getters sign in-scene objects to not-in-scene object fields (e.g. `GetComponentInScene` used on a prefab, the prefab sould not reference to a scene-object. But if you put the target in the scene, then the field should be signed)

## 4.6.1 ##

1.  UI Toolkit: Fix `ShowInInspector` can not correctly draw `Gradient`, `Curve` & `Hash128`
2.  UI Toolkit: Improve the label layout in horizontal layout for Unity's native types (`Vector2` etc.)
3.  UI Toolkit: Fix `ShowInInspector` might fail to draw some properties, give errors and block the rest drawing process

## 4.6.0 ##

UI Toolkit: `ListDrawerSettings` add `string extraSearch`, `string overrideSearch` to allow custom search.

## 4.5.3 ##

1.  UI Toolkit: fix `ListDrawerSettings` can not render items correctly in the new fallback flow
2.  UI Toolkit: fix `ResizableTextArea` did not get disabled with `ReadOnly`, `DisableIf`
3.  Fix demo code blocked the build process [#208](https://github.com/TylerTemp/SaintsField/issues/208)
4.  UI Toolkit: fix `ListDrawerSettings` didn't refresh size when changed by auto getters

## 4.5.1 ##

UI Toolkit: fix `OnValueChanged` broken

## 4.5.0 ##

1.  UI Toolkit: when `SaintsEditor` enabled, list/array can automatically add `SaintsRow` if necessary
2.  UI Toolkit: `ListDrawerSettings`, same as above. Fix incorrect indent for the foldout
3.  UI Toolkit: fix an issue that `PropRange` gave an error when working with list/array
4.  IMGUI: fix height issue in `Table`, [#201](https://github.com/TylerTemp/SaintsField/issues/201)
5.  UI Toolkit: fix width changes in horizontal `Layout`
6.  UI Toolkit: fix `Expandable`, `AnimatorState` foldout out of space when using inside `Layout`
7.  UI Toolkit: fix `UnityEvent` can not be drawn correctly under some circumstances
8.  UI Toolkit: fix `ShowInInspector` can not correctly draw a field when using a parent class type

## 4.4.0 ##

1.  UI Toolkit: `Table` now support showing `Button` & `ShowInInspector`. (Note: Any kind of `Layout` will be ignored)
2.  UI Toolkit: Fix `NoLabel` didn't work when inside a horizontal layout
3.  UI Toolkit: Fix `Table` foldout out of area. If a struct is a field, that field will remove the `foldout`

## 4.3.3 ##

UI Toolkit: Some unity built-in class type has some very weird behavior. Fallback to default drawing flow instead [#200](https://github.com/TylerTemp/SaintsField/issues/200)

## 4.3.2 ##

1.  Fix `SaintsInterface` can not pick a component when there are multiple component matches [#199](https://github.com/TylerTemp/SaintsField/issues/199)
2.  `ReferencePicker` now gives a more friendly error if it's been used on a wrong type
3.  UI Toolkit: fix `ResizableTextArea` did not save the changes

## 4.3.1 ##

1.  Fix `SaintsEditor` can not find a correct typed drawer on first drawing after a domain reload
2.  `SaintsDictionary` now can use the new fallback system, which means if you have a struct/class typed key/value, you can use `Layout`, `Button` etc. in it without add a `SaintsRow` decorator
3.  Fix `AnimatorParam` didn't work on an `AnimatorOverrideController` animator.

## 4.3.0 ##

1.  **Breaking Changes**: `SepTitle` arguments now aligned with `Separator`: `string title`, `EColor color`, `EAlign eAlign`, `int space`
2.  UI Toolkit: `SepTitle` now supports rich text tags.
3.  Fix single `Layout(keepGrouping: false)` still continuously grouping, `LayoutToggle` not working, `LayoutEnd(name)` did not close layout in some cases after version 4.2.0

## 4.2.1 ##

Fix DOTweenPlay... Holy \*\*\*\*...

## 4.2.0 ##

1.  UI Toolkit: Add `PlayaSeparator`, similar to `Separator`, but it can be applied to list/array, and layout system
2.  Improved `Playa*` with layout system. Now `PlayaInfoBox`, `PlayaSeparator` will be applied to the layout if there is one, otherwise to a field/property/method

## 4.1.5 ##

UI Toolkit: Fix IMGUI fallback in Unity 6k

## 4.1.4 ##

UI Toolkit: Fix IMGUI fallback. The fallback flow in 4.1.3 works in Unity 6k, but not in lower version like Unity 2022. This release uses different fallback flow for it.

## 4.1.3 ##

1.  UI Toolkit: Fix disable related function not working since 4.0, [#194](https://github.com/TylerTemp/SaintsField/issues/194)
2.  UI Toolkit: Fix fallback to IMGUI gave empty space drawing [#193](https://github.com/TylerTemp/SaintsField/issues/193)
3.  UI Toolkit: Fix Unity 6k changes that breaks `ResizableTextArea`
4.  UI Toolkit: Fix `SaintsRow(inline: true)` not using inline drawing
5.  UI Toolkit: Improved Layout for `Button`

## 4.1.2 ##

1.  UI Toolkit: Fix fallback to IMGUI lead to multiple drawing [#193](https://github.com/TylerTemp/SaintsField/issues/193)
2.  UI Toolkit: Fix logic of fixing out-area foldout icon

## 4.1.1 ##

1.  Fix a bug that the fallback drawer can not be created if the drawer is inherited from an abstract class [#192](https://github.com/TylerTemp/SaintsField/issues/192)
2.  If a bool field is under any horizontal layout, an `LeftToggle` will be auto applied
3.  If a struct/class/interface field is under any horizontal layout, the label will not be put into a new line

## 4.1.0 ##

1.  UI Toolkit: Improve horizontal layout label (still have some issue for struct/class. Will be fixed soon)
2.  UI Toolkit: Fixes SerializedProperty disposed error [#192](https://github.com/TylerTemp/SaintsField/issues/192)

## 4.0.4 ##

1.  UI Toolkit: Copy/Paste a row in `ListDrawerSettings`/`Table` using either ctrl+c/ctrl+v or RMB is now supported.
2.  UI Toolkit: Add copy/paste ability to many fields, e.g. `Tag`, `Layer`, `Scene`
3.  Fix `SaintsInterface` gave an error when working with auto getters.
4.  Add `SaintsObjInterface<TInterface>` as a shortcut for `SaintsInterface<UnityEngine.Object, TInterface>`.

## 4.0.3 ##

1.  UI Toolkit: `Layer` of string type should not give error when the layer name is an empty string
2.  UI Toolkit: Add right click copy/paste ability to `AdvancedDropdown`, `Dropdown`, `ListDrawerSettings` & `Table`
3.  UI Toolkit: Fix an error when using `PropRange` with int type
4.  IMGUI: Change `EnumToggleButtons` selected one with green background color

## 4.0.2 ##

1.  UI Toolkit: Fix `SaintsEditor` failed to fall back a type drawer if the drawer is inheritance from `SaintsPropertyDrawer` [#187](https://github.com/TylerTemp/SaintsField/issues/187)
2.  `Button` now can display overload and override methods
3.  UI Toolkit: `ShowInInspector` support `char` type

## 4.0.1 ##

1.  UI Toolkit: Fix Unity 6000 injected serialized field can not be properly drawn [#184](https://github.com/TylerTemp/SaintsField/issues/184)
2.  IMGUI: `Table` only rebuild if there are changes happened [#180](https://github.com/TylerTemp/SaintsField/issues/180)
3.  UI Toolkit: `SaintsRow` support copy/paste. Which means serializable struct/class/interface drawn by `SaintsEditor` now support copy/paste just like Unity's default behavior

## 4.0.0 ##

Fix rich text gives error if a close tag has no opening tag

## 4.0.0-preview.5 ##

Fix Enum picker

## 4.0.0-preview.3 ##

1.  UI Toolkit: fix `IMGUIContainer` incorrect draw height when the target field has SaintsField attributes too
2.  UI Toolkit: fix `SaintsEditor` field won't shrink properly when the field is long

## 4.0.0-preview.2 ##

1.  UI Toolkit: fix fallback flow that treats `string` as array/list
2.  UI Toolkit: fix drawer incorrect height when falling back to IMGUI drawer using `IMGUIContainer`
3.  UI Toolkit: fix `SaintsEditor` won't draw a `DecoratorDrawer` of a field

This version is a preview release. For stable release, please use [version 3.36.8](https://github.com/TylerTemp/SaintsField/releases/tag/3.36.8)

## 4.0.0-preview.1 ##

1.  Refactor the `SaintsRow` drawer
2.  Change the flow of how `SaintsPropertyDrawer` & `SaintsEditor` in UI Toolkit fallback to drawers
3.  UI Toolkit: `ShowInInspector` now shows a more grayed-out color for label, to distinguish from the serializable field
4.  UI Toolkit: If you have `SaintsEditor` enabled, or have any saints property added to a serializable class/struct/interface, the `SaintsRow` attribute will automatically be used if the target has no explicit drawer
5.  UI Toolkit: If you have `SaintsEditor` enabled, the order of the property no longer matters. Things like `[Range(0, 1), InfoBox("Saints InfoBox")]` will work as expected. The 3rd party drawer no longer block the saintfield drawer

This version is a preview release. For stable release, please use [version 3.36.8](https://github.com/TylerTemp/SaintsField/releases/tag/3.36.8)

## 3.36.8 ##

1.  UI Toolkit: Add copy/paste ability to `ResizableTextArea`
2.  UI Toolkit: Add copy/paste ability to `PropRange`
3.  UI Toolkit: Add copy/paste ability to `Layer`. `Layer` now gives an error if the layer is not a valid value in project
4.  Add auto validator ability to `Layer`
5.  Fix `LayoutDisableIf`/`LayoutEnableIf`/`LayoutHideIf`/`LayoutShowIf` not working due to previous code changes
6.  Fix `PreferredLabel` not set for some drawers, which protentially cause some label incorrect issue in previous versions

## 3.36.7 ##

1.  UI Toolkit: `Button` with parameters now support interface, class, struct type
2.  Fix `SaintsDictionary` compile error in builds [PR #179](https://github.com/TylerTemp/SaintsField/pull/179) by [@Insprill](https://github.com/Insprill)

## 3.36.6 ##

1.  `EnumToggleButtons` now allow to quick select an enum if it's not a flag. [#139](https://github.com/TylerTemp/SaintsField/issues/139)
2.  Change `EnumFlags` as an alias of `EnumToggleButtons`
3.  UI Toolkit: fix an issue when editing a valued-type key for a dictionary type using `ShowInInspector`

## 3.36.5 ##

1.  UI Toolkit: `ShowInInspector` can now edit a dictionary
2.  Fix a critical issue that when a field is inherited from a `List<,>` or `IReadOnlyList<,>`, some field drawer will recognize its element type wrong and fail (e.g. auto getters)
3.  UI Toolkit: fix some fallback drawer can not display a correct label [#176](https://github.com/TylerTemp/SaintsField/issues/176)
4.  Fix AnimatorParam won't work if the target is inside a prefab which is not loaded into memory by Unity

## 3.36.4 ##

1.  Fix a critical issue that when a field inherited inhered from a `List<,>` or `IReadOnlyList<,>`, some field drawer will recognize it as list and fail (e.g. auto getters)
2.  Cache MemberInfo attributes and other misc optimizations by [@Insprill](https://github.com/Insprill), [PR #175](https://github.com/TylerTemp/SaintsField/pull/175)
3.  Inherent `SaintsDictionaryBase` from `IDictionary` to make it more like a normal dictionary

## 3.36.3 ##

1.  UI Toolkit: `ShowInInspector` can now create/edit polymorphism class, struct & interface
2.  UI Toolkit: Fix `ShowInInspector` losing editing focus when editing an element inside an array/list

## 3.36.2 ##

UI Toolkit: `ShowInInspector` can now edit list/array type

## 3.36.1 ##

1.  UI Toolkit: `ShowInInspector` can now edit a general class type
2.  `Button` no longer gives "Method is never used" warning if you have jetbrains ide package installed (this package is installed default by Unity) [PR](https://github.com/TylerTemp/SaintsField/pull/171) by [@Insprill](https://github.com/Insprill)

## 3.36.0 ##

1.  UI Toolkit: Allow `ShowInInspector` to editor in inspector like Odin. (Does not support list/array, dictionary, null-class yet)
2.  `ShowInInspector` add `byte`/`sbyte` type support ([PR](https://github.com/TylerTemp/SaintsField/pull/164) by [@Insprill](https://github.com/Insprill))
3.  Suppress all compiler warnings of CS0168 & CS0219 caused by preprocessors ([PR](https://github.com/TylerTemp/SaintsField/pull/165) by [@Insprill](https://github.com/Insprill))
4.  `ShowInInspector` no longer try to display a property without a getter

## 3.35.1 ##

Fix auto getters won't apply changes in some cases [#161](https://github.com/TylerTemp/SaintsField/issues/161)

## 3.35.0 ##

1.  `Show/Hide/Disable/Endable-If` now accept sub-fields.
2.  rich label now support `<field />`, `<field.subField/>`, `<field.subField=formatControl />` to display the target field's value.

## 3.34.0 ##

1.  Add `SpineAttachmentPicker` to pick an `attachment` from spine.
2.  Fix Spine related attributes gave error when a target `skeletonData` is missing.
3.  Add `LayoutCloseHere` as a shortcut of `[Layout(".", keepGrouping: false), LayoutEnd(".")]` to include the current field and then close the last named layout group

    `LayoutCloseHere` is useful when you're done with your subgroup, but you might add some field later, but at the point you don't have a field to put a `LayoutEnd`

4.  Add `LayoutTerminateHere` as a shortcut of `[Layout(".", keepGrouping: false), LayoutEnd]` to include the current field and then ternimate the whole layout group

    `LayoutTerminateHere` is useful when you're done with your group, and your script is also done here (so nowhere to put `EndLayout`). Oneday you come back and add some new fields, this attribute can avoid them to be included in the group accidently.
5.  Add `DefaultExpand` and `ArrayDefaultExpand`
6.  Remove `defaultExpanded` from `Table`, use `ArrayDefaultExpand` instead

## 3.33.3 ##

1.  UI Toolkit: fix `Table` add/remove button can not click after version 3.32.0
2.  `Table` add `bool defaultExpanded=false`, `bool hideAddButton=false`, `bool hideRemoveButton=false` parameters [#125](https://github.com/TylerTemp/SaintsField/issues/125)

## 3.33.2 ##

1.  Change the layout of `EnumFlags` so it can handle a large enum without displaying a super long list
2.  **Breaking Changes**: `AutoExpanded` is removed from `EnumFlags`

## 3.33.1 ##

1.  Add constructor for `SaintsDictionary<,>` so it can be created exactly like a standard c-sharp `Dictionary<,>`
2.  If the key/value for `SaintsDictionary<,>` is a general class/struct which already has a custom drawer, use that custom drawer rather than flat it.
3.  Fix `SaintsDictionary<,>` can not detect the serialized field when get inherited

## 3.33.0 ##

1.  Add `Adapt` which can work with `PropRange`
2.  Add `PropRange` support for `Auto Validator`9
3.  UI Toolkit: fix `OverlayRichLabel(end: true)` incorrect overlap
4.  IMGUI: update `Table` on every draw [#157](https://github.com/TylerTemp/SaintsField/issues/157)

## 3.32.1 ##

1.  Add Auto Validator for `MinValue`, fix `MinValue` not get called on first inspecting of the field in IMGUI. Fix `MinValue` use shared error message when using on a list in IMGUI.
2.  Same fix for `MaxValue`
3.  Refactor IMGUI drawer when no attribute is provided
4.  `Scene` add a parameter to allow to save a full-path scene name in build rather than just the name
5.  `ParticlePlay` now will disable the button if the target gameObject is not active. It no longer report an error if the target is `null`. Use `Required` for this purpose.
6.  Rename `FuckDOTween` to `DOTweenDetectPanel` [#152](https://github.com/TylerTemp/SaintsField/issues/152)
7.  Add `EXP.ForceReOrder` to config auto getters to re-order the result (old behavior). This will make the list/array un-reorderable. [#153](https://github.com/TylerTemp/SaintsField/issues/153)

## 3.32.0 ##

1.  `ArraySize` now support callback argument to dynamically limit the size.
2.  UI Toolkit: fix a bug that `ListDrawerSettings` without paging can not set the size correctly.

## 3.31.1 ##

1.  `SaintsDictionary` now can flatten fields the key/value of a general strict/class
2.  `OnButtonClick` and `OnEvent` in UI Toolkit now can check the event signing while the target is being inspected
3.  Remove a log when rich label has a bad label format
4.  `Expandable` now support addressable reference
5.  UI Toolkit: `Expandable` now support a `GameObject`

## 3.31.0 ##

Add `SaintsDictionary<,>`. It allows:
1.  Allow any type of kay/value type as long as `Dictionary<,>` allows
2.  Give a warning for duplicated keys
3.  Allow search for keys & values
4.  Allow paging for large dictionary
5.  Allow inherent to add some custom attributes, especially with auto getters to gain the auto-fulfill ability.

## 3.30.2 ##

Fix auto getters didn't refresh the sources when hierarchy changed [#150](https://github.com/TylerTemp/SaintsField/issues/150)

## 3.30.1 ##

1.  Add `SphereHandleCap` which can draw a sphere in the scene
2.  **Breaking Changes**: change the arguments of `DrawLabel` to support dynamic color, arguments of `DrawLine`, `DrawArrow` for better usage case support
3.  `AdvancedDropdown` now can accept any `IEnumerable<object>` return type
4.  Add alpha argument for `GUIColor` when using `EColor` parameter

Note: all `Handle` attributes (draw stuff in the scene view) are in stage 1, which means the arguments might change in the future.

## 3.29.0 ##

1.  Add `DrawWireDisc` to trace an object in the scene drawing a disc.
2.  `AdvancedDropdown` now will use all the static value from the type when you omit `funcName`.

## 3.28.0 ##

1.  Add `TableColumn` to merge multiple columns into one
2.  UI Toolkit: all buttons that returns `IEnumerator` now will display a loading icon when the coroutine is running
3.  fix `Table` can not disable related buttons when using with `ArraySize`
4.  IMGUI: fix multiple target editing gives error when table sizes are not equal, [#140](https://github.com/TylerTemp/SaintsField/issues/140)
5.  Auto getters on lists/array now no longer force the target to be ordered as what the resources are found, [#145](https://github.com/TylerTemp/SaintsField/issues/145)

## 3.27.1 ##

1.  IMGUI: `Expandable` now internally uses `SaintsRow` for a better rendering result [#142](https://github.com/TylerTemp/SaintsField/issues/142)
2.  IMGUI: Fix a bug that when you select an object, then select nothing, then select back, some attribute might get broken with disposed target error
3.  IMGUI: Fix a potential bug in auto getters
4.  Fix `Troubleshoot` didn't display a completed status

## 3.27.0 ##

1.  Add `SpineSlotPicker`
2.  UI Toolkit: `AdvancedDropdown` remove logs when searching

## 3.26.1 ##

1.  IMGUI: fix `Table` didn't update when size is changed externally
2.  Fix `Table` drag and drop
3.  Fix `ListDrawerSettings` drag and drop [#127](https://github.com/TylerTemp/SaintsField/issues/127)

## 3.26.0 ##

1.  Optimize auto getters. Some auto getters now will use Unity's built-in API first which is way faster than the `XPath` logic.

    They'll also only refresh the hitting resources when you have changes in project (rather than inside a fixed loop)
2.  Add `SpineSkinPicker` to pick a spine skin from a spine skeleton.
3.  Improve auto getters how they find the scene for `scene::` selector.
4.  Fix `I2Loc` package compile error on build.

## 3.25.1 ##

1.  IMGUI: `LocalizedStringPicker` is now supported in IMGUI too.
2.  (Experimental): Optimize auto getters. This feature is disabled by default. Add `SAINTSFIELD_AUTO_GETTER_RESOURCE_OPTIMIZE` to try. This feature will be enabled by default when it's stable.

## 3.25.0 ##

1.  UI Toolkit: Add `LocalizedStringPicker` for [I2 Localization](https://inter-illusion.com/tools/i2-localization). Enable it in `Window` - `Saints` - `Enable I2 Localization Support`
2.  UI Toolkit: fix data didn't get saved if the fallback drawer is a IMGUI drawer
3.  UI Toolkit: fix `ResiziableTextArea` didn't update the display when the value is changed by external code.
4.  UI Toolkit: fix `AdvancedDropdown` search might miss some results when multiple value uses the same last name.
5.  UI Toolkit: now `AdvancedDropdown` support search for paths too (previously only support value search). This is only avaiable for UI Toolkit because IMGUI uses Unity's built-in version and lack of this ability.
6.  UI Toolkit: now `AdvancedDropdown` search will display its parent path.

## 3.24.0 ##

Add `SaintsField.Playa.SaintsNetworkBehaviour` to allow rendering `Button` etc. inside Unity's [Netcode for Game Objects](https://docs-multiplayer.unity3d.com/netcode/current/about/) behavior.

## 3.23.0 ##

1.  Add `AddressableScene` to pick a scene from `Addressable` assets
2.  Move `Addressable` related function to a separated `asmdef` for a better code organization

## 3.22.2 ##

1.  UI Toolkit: Fix `ListDrawerSettings` didn't update the total count when size is changed externally [#123](https://github.com/TylerTemp/SaintsField/issues/123)
2.  UI Toolkit: Fix `ValidateInput` has debug log [#134](https://github.com/TylerTemp/SaintsField/issues/134)
3.  Improve the logic of `Troubleshoot` so it can detect method etc.
4.  IMGUI: Fix `InfoBox` show extra space when hidden [#126](https://github.com/TylerTemp/SaintsField/issues/126)

## 3.22.1 ##

1.  Fix `ListDrawerSettings` can not detect a size change and update display [#123](https://github.com/TylerTemp/SaintsField/issues/123)
2.  Fix UI Toolkit code leak to IMGUI version [#124](https://github.com/TylerTemp/SaintsField/issues/124)

## 3.22.0 ##

1.  Add `Table` to show a list/array of class/struct/`ScriptableObject`(or `MonoBehavior` if you like) as a table
2.  Add `Window/Saints/Troubleshoot` to quickly check why some attributes not working.
3.  UI Toolkit: Fix `AdvancedDropdown` won't update the label when the value is changed externally.
4.  Fix `SpineAnimationPicker` made the project unable to build.

## 3.21.1 ##

1.  IMGUI: `SpineAnimationPicker` is now supported in IMGUI too.
2.  Modify the icon of `SpineAnimationPicker` to be more clear.

## 3.21.0 ##

1.  Add `SpineAnimationPicker` to pick a spine animation.

    [`Spine`](http://en.esotericsoftware.com/spine-in-depth) has [Unity Attributes](http://en.esotericsoftware.com/spine-unity) like `SpineAnimation`,
    but it has some limit, e.g. it can not be used on string, it can not report an error if the target is changed, mismatch with skeleton or missing etc.

    `SainsField`'s spine attributes allow more robust references, and are supported by `Auto Validator` tool, with searching supported.
2.  Rename `Auto Runner` to `Auto Validator`
3.  Add `Scene` validation in `Auto Validator`

## 3.20.0 ##

1.  Add `ShaderParam` to select a shader parameter from a `shader`, `material` or `renderer`
2.  Add `ShaderKeyword` to select a shader keyword from a `shader`, `material` or `renderer`

## 3.19.3 ##

1.  UI Toolkit: if the color is not in the `ColorPalette`, it will give a warning icon.
2.  `ColorPalette` now supported by auto runner validation.
3.  Fix auto runner extra resources won't work with GameObject type.
4.  UI Toolkit: fix `Button` IEnumerator broken
5.  IMGUI: `ColorPalette` is now supported in IMGUI

## 3.19.2 ##

UI Toolkit: fix button Enumerator

## 3.19.1 ##

UI Toolkit: fix fallback drawer with decorator attribute(s).

## 3.19.0 ##

1.  UI Toolkit: Add `ColorPalette` to pick a color from a list of colors (IMGUI support will be added later)
2.  IMGUI: Fix drawer fallback issue [#119](https://github.com/TylerTemp/SaintsField/issues/119)
3.  UI Toolkit: Fix drawer can not fall back if a third party attribute is in the middle of attributes
4.  Fix `Button` gives errors when using non-dynamic label with some `Playa*` attributes

## 3.18.1 ##

1.  `Button` label now support rich text, and also support dynamic callback text
2.  Fix auto getters gives errors when the list/array need to reduce the size

## 3.18.0 ##

1.  Auto Runner now can check the `OnValidate` method, and will notice you if the method throw an error and/or make a `Debug.LogError`
2.  Fix auto getters throw an error if the target asset doesn't match some required condition
3.  Auto Runner no longer serialize the result into the file
4.  Fix Auto Runner can not properly display the field because the scene gets close during the process
5.  Auto Runner now will allow you restore your opened scenes after finished
6.  Add an [Auto Runner example code](https://github.com/TylerTemp/SaintsField/blob/master/Editor/AutoRunner/AutoRunnerTemplate.cs) so you can easily make a target assets group for validation

## 3.17.1 ##

1.  Fix auto getters won't work if multiple targets use the same field name for array/list
2.  IMGUI: `AddressableResource` is not supported in IMGUI too

## 3.17.0 ##

1.  `ValidateInput` is now supported by Auto Runner.
2.  `AboveImage`, `BelowImage`, `AssetPreview` now works on Addressable `AssetReference` type.
3.  UI Toolkit: `ValidateInput` now only run when:
    1.  the inspecting target is changed
    2.  the project is changed
    3.  some assets are changed

    instead of every 100 ms. You can still enable the loop checking in `SaintsConfig`
4.  Change Auto Runner so you can have multiple config for different purposes.

## 3.16.0 ##

1.  Auto runner now supports auto getters!
2.  UI Toolkit: fix auto getters update loop won't get triggered
3.  Fix auto getters can not process `SaintsInterface` correctly
4.  Improve the performance of auto runner, also give a dialog message if the opening scene is dirty

## 3.15.1 ##

1. Better `Auto Runner` serialization and drawer
2. IMGUI: Fix auto getters might fail when refreshing the resources
3. IMGUI: All kind of buttons now support `IEnumerator` return type (same as UI Toolkit)
4. IMGUI: `Auto Runner` is now supported in IMGUI
5. IMGUI: `Layout` with border or foldout, can now indent a bit for array and generic type, to increase the readability
6. IMGUI: `Layout` foldout icon is now in gray color instead of white

## 3.15.0 ##

1.  UI Toolkit: Add `AddressableResource` for `AssetReference` inline editing
2.  Using `Required` on addressable's `AssetReference` will check if the target asset is valid
3.  UI Toolkit: `AutoRunner` now can specify if you want to skip the hidden fields (hidden by `ShowIf`, `HideIf`. Not work for `LayoutShowIf`, `LayoutHideIf`)

## 3.14.1 ##

1.  Overhaul the auto getters. This might be related to [#102](https://github.com/TylerTemp/SaintsField/issues/102).

    The issue is because, usually you can just `SerializedProperty.SerializedObject.ApplyModifiedProperties()`. However, if the serialized target is newly created, this behavior will fail, for no good reason. This behavior is not documented in Unity's API.

    To resolve this, UI Toolkit will delay the action a bit later. IMGUI will attempt multiple times.

    This version also makes the auto getters for list not depending on the first element drawer. This means three things:

    1.  When working with `ListDrawerSettings`, search function will not trigger the auto getters re-running.
    2.  Draging element in list will not cause any troubles now. But the value will swap back once auto getters auto updated. (auto updating is depended on your configuration)
    3.  Better performance, especially for IMGUI.

2.  UI Toolkit: A simple validation tool under `Window` - `Saints` - `Auto Runner`, related to [#115](https://github.com/TylerTemp/SaintsField/discussions/115)

    This tool allows you to check if some target has `Required` but not filled. You can specify the targets as you want. Currently, it supports scenes, and folder searching.

    This tool is very simple, and will get more update in the future.

    This tool is only available for UI Toolkit at the moment.

3.  **Breaking Changes**: If you use `IWrapProp`, you need to change

    ```csharp
    // an auto getter
    private string EditorPropertyName => nameof(myField);
    ```

    to

    ```csharp
    // a static field (private or public, with or without readonly)
    private static readonly string EditorPropertyName = nameof(myField);
    ```

## 3.13.1 ##

1.  UI Toolkit: Fix `SaintsEditor` created many unused empty `VisualElement`
2.  UI Toolkit: Fix rich label style might be null when falling back to IMGUI drawer
3.  UI Toolkit: Fix `SaintsEditorWindow` can not vertically scroll when the window is very high

## 3.13.0 ##

1.  Add `AssetFolder` to pick a folder under `Assets` folder.
2.  Add `ResourceFolder` to pick a folder under Unity's `Resources` folders

## 3.12.1 ##

1.  Fix `RequireType` didn't give a correct component when using with `interface`
2.  Fix `ShowInInspector` sometimes can not draw a correct value when a nested field is null

## 3.12.0 ##

1.  Add `SaintsEditorWindow` to easily make an `EditorWindow`.
2.  IMGUI: Fix `OnValueChanged` didn't work with `Dropdown` and `AdvancedDropdown`

## 3.11.0 ##

1.  Add `FlagsDropdown` to toggle flags with search support, [#96](https://github.com/TylerTemp/SaintsField/issues/96)
2.  `AnimatorState` now supports `RuntimeAnimatorController` type, [#113](https://github.com/TylerTemp/SaintsField/discussions/113)
3.  IMGUI: Fix `EnumFlags` does not support rich text

## 3.10.0 ##

1.  Add `DrawLine` to draw a line between different objects
2.  Add `ArrowHandleCap` to draw an arrow between different objects without `SaintsDraw` installed
3.  Add `GUIColor` to color a field, [#107](https://github.com/TylerTemp/SaintsField/issues/107)

## 3.9.1 ##

1.  IMGUI: Fix `DrawLabel` won't work on array/list
2.  IMGUI: `SaintsArrow` is now available in IMGUI
3.  Fix `ReferencePicker` didn't work if the definition is inside a generic class etc. [#112](https://github.com/TylerTemp/SaintsField/issues/112)

## 3.9.0 ##

1.  UI Toolkit: Add `SaintsArrow` to draw arrows in the scene (IMGUI support will be added later)
2.  UI Toolkit: Fix auto-getters get looped calls when changing ordered in an array/list

## 3.8.0 ##

1.  Add `PositionHandle` which can change position of target field in scene view. The target can be either a `GameObject`, a `Component`, or a Vector2/Vector3 target.
2.  IMGUI: fix `DrawLabel` won't disappear when you select away
3.  UI Toolkit: fix auto-getters might get looped calls in list/array
4.  UI Toolkit: fix `AnimatorParam` can't display the correct label with `RichLabel`
5.  `DrawLabel` now support to draw a label for a `Vector2` or `Vector3` field with `Space` argument
6.  `AnimatorState` now support `AnimatorOverrideController`

## 3.7.2 ##

UI Toolkit: Fix `PlayaInfoBox` won't hide when `show` returns `false`

## 3.7.1 ##

1.  UI Toolkit: All the buttons now support `Coroutine`. If the target function returns an `IEnumerator`, the button will start a coroutine and wait for it to finish.
2.  UI Toolkit: Fix `ProgressBar` won't display updated value if the value is changed externally.

## 3.7.0 ##

1.  Add `LayoutShowIf`, `LayoutHideIf`, `LayoutEnableIf`, `LayoutDisableIf` to toggle show/enable status of an entire layout group. [#100](https://github.com/TylerTemp/SaintsField/issues/100), [#73](https://github.com/TylerTemp/SaintsField/issues/73)
2.  Fix auto getter accesses disposed property in some cases in `SaintsEditor`

## 3.6.1 ##

1.  IMGUI: Fix accessing disposed `SerializedProperty`, [#102](https://github.com/TylerTemp/SaintsField/issues/102)
2.  IMGUI: Split config for auto getters from UI Toolkit, and change the default behavior of IMGUI auto getters to be never update while on inspector (same as old behavior of auto getters). Might be related to [#98](https://github.com/TylerTemp/SaintsField/issues/98)
3.  IMGUI: Fix `RichLabel` has some indent and truncate issue with `LeftToggle` and `ResiziableTextArea`
4.  Fix Auto Getters won't work if you disabled the update
5.  UI Toolkit: Remove some unnecessary call to improve some performance
6.  UI Toolkit: Now scene view will notice you if there is an auto-getter signed a value to a field.

## 3.6.0 ##

1.  Fix auto getters `includeInactive` checked the `gameObject` itself is enabled, but should be `activeInHierarchy`, [#103](https://github.com/TylerTemp/SaintsField/issues/103).
2.  Add `DrawLabel` handle to draw label in the scene view, [#95](https://github.com/TylerTemp/SaintsField/issues/95)
3.  Improve the logic of how `SaintsField Config` is loaded to reduce the times of loading the config.
4.  UI Toolkit: fix auto getters won't work if you completely disable the update loop.

Since this version we start to use the `semantic versioning` for version number.

## 3.5.2 ##

1.  Fix multiple auto getters on a same field will cause partly filled values.
2.  Add `bool delayedSearch = false` for `ListDrawerSettings` to delay the search until you hit enter or blur the search field

## 3.5.1 ##

1.  Performance improvement, mainly for UI Toolkit, and partly for IMGUI, [#98](https://github.com/TylerTemp/SaintsField/issues/98)
2.  `SaintsFieldConfig` add `delay` and `update interval` for auto getters so you can have better control about it.

    It's recommended to set `delay` to 100 and `update interval` 0 (means disabled), because usually you'll not need to frequently check the resources. Everytime clicking on the target will do an update, which is enough for most cases.

## 3.5.0 ##

1.  UI Toolkit: Fix an issue with `MinMaxSlider(free: true)` that the high/low is jump back to code value when you input an out-ranged value, then slide back to in-range value
2.  Fix `Button` won't work if there are two methods with the same name (but different arguments overload) in the same class, [#104](https://github.com/TylerTemp/SaintsField/issues/104)
3.  UI Toolkit: Fix `OnValueChanged` won't get triggered when a `SerializeReference` field is changed, [#97](https://github.com/TylerTemp/SaintsField/issues/97)

    **Known Issue**:

    Unity changed how the `TrackPropertyValue` and `RegisterValueChangeCallback` works. Using on a `SerializeReference`, you can still get the correct callback, but the callback will happen multiple times for one change.

    Using `OnValueChanged` on an array/list of `SerializeReference` can cause some problem when you add/remove an element: the `Console` will give error, and the inspector view will display incorrect data. Selecting out then selecting back will fix this issue.
    However, you can just switch back to the old way if you do not care about the field change in the reference field, (Because Unity, still, does not fix related issues about property tracking...) by clicking `Window` - `Saints` - `Create or Edit SaintsField Config` and change the config here.

    These two issues can not be fixed unless Unity fixes it.

    See: [1](https://issuetracker.unity3d.com/issues/visualelements-that-use-trackpropertyvalue-keep-tracking-properties-when-they-are-removed), [2](https://issuetracker.unity3d.com/issues/visualelement-dot-trackpropertyvalue-doesnt-invoke-the-callback-when-the-property-is-under-serializereference-and-serializefield-attributes)

4.  `SaintsEditor`: Add `OnArraySizeChanged` to watch the array size change, [#97](https://github.com/TylerTemp/SaintsField/issues/97)

## 3.4.12 ##

Fix not work with Unity < 2021.3

## 3.4.11 ##

1.  `SaintsRow` now support managed reference type. [#80](https://github.com/TylerTemp/SaintsField/issues/80)
2.  Add `Window/Saints/Create or Edit SaintsField Config` config tweak so you can change the default behavior of auto getters. [#72](https://github.com/TylerTemp/SaintsField/issues/72#issuecomment-2453595293)
3.  UI Toolkit: fix auto-indent for foldout in nested layout can incorrectly indent some fields.

## 3.4.10 ##

Fix a bug that low/high input in `MinMaxSlider` with `free: false` won't work and get reset to min/max value, [#94](https://github.com/TylerTemp/SaintsField/issues/94)

## 3.4.9 ##

1.  Add `EUnique.Remove`, `EUnique.Disable` for `Dropdown` & `AdvancedDropdown`. When using on a list/array, a duplicated option can be removed or disabled.
2.  IMGUI: `Expandable` fix repeatedly creating `SerializedObject` and lead to un-editable fields. Possibly related to [#78](https://github.com/TylerTemp/SaintsField/issues/78)
3.  IMGUI: many IMGUI only parameters are removed from `AdvancedDropdown`.

## 3.4.8 ##

1.  Using `Dropdown`/`AdvancedDropdown` directly on an enum field (without specifying the callback) will allow you to pick
    up one enum, despise whether the enum is `[Flags]` or not. This is useful when you want to pick up one enum value.  [#81](https://github.com/TylerTemp/SaintsField/issues/81)
2.  Using `RichLabel` on an enum will allow `Dropdown`/`AdvancedDropdown` to change the name displayed for each enum item.
    The `EnumFlags` will also change the button's name accordingly. Please note: only standard Unity's RichText label is supported yet.
    Extended tag like `<icon>`, `<label>` and extended color name will not be supported at the point.

## 3.4.7 ##

1.  Fix `OnEvent` and `OnButtonClick` saving target incorrect and gives error.
2.  Fix `GetByXPath` failed to find the correct target.

## 3.4.6 ##

1.  Fix `OnEvent` and `OnButtonClick` wouldn't save the result.
2.  Fix `Dropdown` and `AdvancedDropdown` gave error when working with `long` type, [#92](https://github.com/TylerTemp/SaintsField/issues/92)
3.  Re-paint icons used in this project

## 3.4.5 ##

UI Toolkit: fix `MinMaxSlider` with `free` can display wrong slider when manually input.

## 3.4.4 ##

Allow free input value in `MinMaxSlider` if you manually input int the field, [#48](https://github.com/TylerTemp/SaintsField/issues/48)

## 3.4.3 ##

UI Toolkit: Fix `Get*` attributes won't save the value

## 3.4.2 ##

1.  Fix `GetComponentInScene` won't search a disabled object
2.  Fix auto-getter attributes support for `SaintsInterface`
3.  IMGUI: fix `OnValueChanged` did not work

## 3.4.1 ##

1.  UIToolkit: Fix `ShowInInspector` won't disable the updated value
2.  Fix `LayoutEnd` will make the following fields visible like `ShowInInspector`
3.  Add `DOTweenStart` as an alias of `DOTweenGroup`

## 3.4.0 ##

This upgrade contains **Breaking Changes**! Though it will not break your code, but some behavior is adjusted. Please read before upgrade.

**Bug Fix**:

1.  UI Toolkit: Fix `FieldType` won't update the value if the value is changed externally.
2.  Fix value sign error if the field is in a list/array in some cases.

**Breaking Changes**:

Since this version, `GetComponent*`, `FindComponent`, `GetPrefabWithComponent`, `GetScriptableObject` is inherent under `GetByXPath` (which will be documented separately). The behavior for these attributes is changed as:

*   If target is mis-matched, it'll be auto-resigned to the correct value. (Except `GetComponentByPath`, which will give you a reload button)
*   If the target is not found, it'll be auto-resigned to null. (Except `GetComponentByPath`, which will give you a remove button)
*   All attributes optionally receives `EXP` as the first argument, which has:

    *   `NoInitSign`: do not sign the value if the value is null on firsts rendering.
    *   `NoAutoResignToValue`: do not sign the value to the correct value on the following renderings.
    *   `NoAutoResignToNull`: do not sign the value to null value if the target disappears on the following renderings.
    *   `NoResignButton`: when `NoAutoResign` is on, by default there will be a `reload` button when value is mismatched. Turn this on to hide the `reload` button.
    *   `NoMessage`: when `NoAutoResign` and `NOResignButton` is on, by default there will be an error box when value is mismatched. Turn this on to hide the error message.
    *   `NoPicker`: this will remove the custom picker. This is on by default (if you do not pass `EXP` as first argument) to keep the consistency.
    *   `KeepOriginalPicker`: UI Toolkit only. By default, when a custom picker is shown, Unity's default picker will hide. This will keep Unity's picker together.
    *   `Silent` = `NoAutoResign | NoMessage`. Useful if you want to allow you to manually sign a different value with no buttons and error box.
    *   `JustPicker` = `NoInitSign | NoAutoResignToValue | NoAutoResignToNull | NoResignButton | NoMessage`. Do nothing but just give you a picker with matched targets.
    *   `Message` = `NoAutoResignToValue | NoAutoResignToNull | NoResignButton`. Just give an error message if target is mismatched.

All these attributes except `GetComponentByPath` uses `EXP.NoPicker | EXP.NoAutoResignToNull` as default.

Upgrading from previous version, you may notice:

1.  As these attributes complain less when missing the target, you may want to add a `[Required]` together.
2.  If you have same component added multiple times on the same target, it might only find the first one of them.

I'll update the document about `GetByXPath` soon.

## 3.3.9 ##

**Experimental** IMGUI for `GetByXPath`

## 3.3.8 ##

1.  `ArraySize` allow to set range, implements [#77](https://github.com/TylerTemp/SaintsField/issues/77)
2.  If you have `ListDrawerSettings` enabled, the `Add` and `Remove` buttons will be disabled/enabled accordingly if you also have `ArraySize`
3.  Improve logic and fix some bugs for `ListDrawerSettings` for IMGUI
4.  **Experimental** `GetByXPath` fix predicates parsing

## 3.3.7 ##

1.  Use `AdvancedDropdown` for `ReferencePicker`, implement [#87](https://github.com/TylerTemp/SaintsField/issues/87)
2.  UI Toolkit: Fix `AdvancedDropdown` long text align, fix no auto-focus in search field

**Experimental Feature**

Since this version, a new attribute called `GetByXPath` is added (only support UI Toolkit yet). This attribute is designed to be the super class of `GetComponent*`, `GetPrefab` etc.

I'm still working on it, but most used features are already there. The API is not documented yet. The syntax only has [some notes in Chinese](https://github.com/TylerTemp/SaintsField/blob/master/Runtime/SaintsXPathParser/README.md) if you're interested.

I'm actively working on this feature, hopefully to make it available ASAP. In the meantime, I now start to processing all the pending issues.

## 3.3.6 ##

Fix broken addressable support due to last version's refactor.

## 3.3.5 ##

1.  Fix inconsistent log of `ShowIf` and `HideIf`(also `PlayaShowIf`, `PlayaHideIf`):

    1.  As `[ShowIf]` will show the field, now `[HideIf]` will hide the field.
    2.  The `Or` logic is not completely correct for `HideIf`, especially with `EMode` config.

2.  Now you can use `[ShowIf(false)]`, `[HideIf(true)]` to directly show or hide the target field.
3.  UI Toolkit: fix array/list/struct foldout out of space when using `Layout`

## 3.3.4 ##

1.  Fix `PlayaShowIf`/`PlayaHideIf` could not be used more than once on the same target.
2.  IMGUI: Fix missing decorators. If you see duplicated decorators in your project, go: `Window` - `Saints` - `Enable IMGUI duplicated decorator fix`.
3.  IMGUI: Fix inconsistent height update for `InfoBox` and `ResiziableTextArea` in Unity 2022.3.46, [#85](https://github.com/TylerTemp/SaintsField/issues/85).
4.  IMGUI: Fix `PostFieldButton`, `AboveButton`, `BelowButton` use shared error message when in a list/array.
5.  Change `null` value color for `ShowInInspector`.
6.  Fix `ShowInInspector` can not detect a dictionary when the target is `IReadOnlyDictionary<,>`

## 3.3.3 ##

1.  UI Toolkit now can fall back to an IMGUI custom drawer if the target field is specified to be drawn by an IMGUI drawer (note: `<icon>` in `RichLabel` will not work and will get removed).
2.  Change the order of static/readonly field of `ShowInInspector` so it can stay at the position where it declared. Change the order of `property` to be above `method`.
3.  Fix compile error on old Unity version.
4.  `ColorToggle` supports `Graphic` (`text`, `TMP_Text`, `Image` etc). [#83](https://github.com/TylerTemp/SaintsField/issues/83)

## 3.3.2 ##

1.  Fix `Required` not work on every element of list/array.
2.  Fix `RichLabel` etc. failed to find a correct fallback drawer like `UnityEvent`

## 3.3.1 ##

Fix `Dropdown` & `AdvancedDropdown` not work on list/array.

## 3.3.0 ##

This upgrade **CONTAINS BREAKING CHANGES**, read before you upgrade.

1.  **Breaking Changes**: `InfoBox` now default at top. parameter `above` has been renamed to `below`. If you use `[InfoBox(..., above: true)]`, you will need to remove the `above`, or change it to `below`
2.  Add `BelowInfoBox` to show at below.
3.  Fix `Attribute`-s finding error when there is an `abstract class` in inherent, related to [#79](https://github.com/TylerTemp/SaintsField/issues/79)
4.  Add `LayoutStart` as an alias of `LayoutGroup`. `LayoutGroup` is now deprecated (not removed).
5.  Add `PlayaInfoBox` for any property/field/method with rich text supports, implements [#71](https://github.com/TylerTemp/SaintsField/issues/71)
6.  IMGUI: fix incorrect display for `Separator` when `EAlign` is `End`.
7.  `$` prefix to set parameter as a callback/property

## 3.2.6 ##

1.  Improved `LayoutGroup` which supports `./GroupName` to add nested subgroup. [#67](https://github.com/TylerTemp/SaintsField/issues/67)
2.  IMGUI: better visual display for `TitledBox`, `FoldoutBox` and foldout tabs. [#64](https://github.com/TylerTemp/SaintsField/issues/64)

## 3.2.5 ##

`GetResourcePath` etc. support some build-in object types like `AudioClip`. [#69](https://github.com/TylerTemp/SaintsField/pull/69)

## 3.2.4 ##

1.  IMGUI: fix `Expandable` won't save the changed value.
2.  Fix `Required` won't work in parent of an inherited class.
3.  Fix `FieldType` won't work in array/list.
4.  Allow `FieldType` with `compType=null` to by-pass the issue that Unity won't show all the prefabs with expected component in the picker.

## 3.2.3 ##

1.  IMGUI: fix disposed access.
2.  IMGUI: fix `ProgressBar` dragging changes all instance inside array.

## 3.2.2 ##

1.  Fix possible disposed attribute access, fixes [#62](https://github.com/TylerTemp/SaintsField/issues/62)
2.  Pause `GetComponent*`, `GetScriptableObject`, `OnButtonClick` etc. when entering play mode

## 3.2.1 ##

1.  Rich label now supports `<container.Type />` to display the class/struct name of the container of the field, and `<container.Type.BaseType />`.
2.  `Separator` to draw text, separator, spaces for field on above / below with rich text & dynamic text support.
3.  `Layout`, `LayoutGroup` now supports `marginTop`, `marginBottom`, fixes [#52](https://github.com/TylerTemp/SaintsField/issues/52)
4.  IMGUI: fixes `Layout` broken inside `SaintsRow`

## 3.2.0 ##

1.  **Breaking Changes**: `GetComponentInChildren`, `GetComponentInParent`, `GetComponentInParents` will search the target itself, which means it's now the same behavior as Unity's build-in functions. No more surprises. Fixes [#56](https://github.com/TylerTemp/SaintsField/issues/56)
2.  **Breaking Changes**: `GetComponentInParents` now have `bool includeInactive = false` as the first argument to align with Unity's build-in function. Be aware this might break your existing code
3.  `GetComponentInChildren`, `GetComponentInParent`, `GetComponentInParents` now have `bool excludeSelf = false` argument to exclude the target itself from searching.
4.  `OnEvent` name now support dot to fetch property
5.  **Breaking Changes**: Since this version, for `Enable`/`Disable`/`Show`/`Hide`-`If`, the `EMode` argument now has the same operation logic with other arguments (in previous version it has a higher priority to shadow other arguments). This might break your existing code.

    Thanks, [@Lx34r](https://github.com/Lx34r), for [PR55](https://github.com/TylerTemp/SaintsField/pull/55)
6.  `ShowInInspector` now can show a dictionary (or any object implements `IDictionary<,>`), fixes [#57](https://github.com/TylerTemp/SaintsField/issues/57)
7.  `ShowInInspector` now can show public fields & properties of any type

## 3.1.5 ##

1.  Add `ELayout` shortcut:

    *   `TitleBox` = `Background | Title | TitleOut`
    *   `FoldoutBox` = `Background | Title | TitleOut | Foldout`
    *   `CollapseBox` = `Background | Title | TitleOut | Collapse`

    And improve the appearance for UI Toolkit with foldout/collapse + title.

2.  UI Toolkit: `Layout` now have some space with fields
3.  Fix drawer fallback not work for array/list
4.  Fix possible property disposed access
5.  UI Toolkit: Improved `AdvancedDropdown` position
6.  Fix `ListDrawerSettings` error when searching a enum field
7.  `ListDrawerSettings` now can search the child field when the target is a `ScriptableObject`

## 3.1.4

1.  Fix `EnableIf` not work with Value Comparison
2.  Fix [#42](https://github.com/TylerTemp/SaintsField/issues/42) GetComponent etc need better error handling and report
3.  Fix callback won't fill null parameter value when the value of the target is null
4.  Deprecated `PlayaArraySize`. Just use `ArraySize` instead.
5.  Fix `SaintsInterface` drawer did not work inside array.
6.  [#45](https://github.com/TylerTemp/SaintsField/issues/45): Now `GetComponent*` works with array/list, and will be auto filled if you have `SaintsEditor` enabled.
7.  UI Toolkit: Fix `AdvancedDropdown` out of screen.

## 3.1.3

Value Comparison for Show/Hide/Enable/Disable-If

Now the string can have `!` prefix to negate the comparison.

And `==`, `!=`, `>` etc. suffix for more comparison you want.

## 3.1.2

1.  `AssetPreview` now will load the preview of the `gameObject` if the target is a `Component`. Useful when you use a script type to reference a prefab.
2.  Fix `SaintsInterface` won't work when T is a super class of ScriptableObject.
3.  **Breaking Changes**: `ISaintsArray` has been removed, use `IWrapProp` instead.
4.  Now most decorators can be used on `SaintsArray`, `SaintsList` and `SaintsInterface`.
5.  Now `Dropdown` and `AdvancedDropdown` supports struct value too.
6.  Add document for `SaintsArray`, `SaintsRow` about custom drawer.

## 3.1.1

1.  Fixed: `AssetPreview` should not destroy the texture and lead to empty image.
2.  UI Toolkit: Better `ELayout.TitleOut` with foldout mode for `[Layout]`.
3.  Add `ListDrawerSettings`  to search and paging a large list/array.

## 3.1.0

1.  Layout system now have `LayoutGroup`, `LayoutEnd` to quickly group many fields together.
2.  DOTweenPlay tools now have `DOTweenPlayGroup`, `DOTweenPlayEnd` to quickly group many DOTweenPlay methods together.
3.  Layout now use the last config for the target group, this is useful when you want to inherent but want to change config of parent's Layout group.

Note: This version re-worked the layout system and might break the existing functions. Report a bug if you face any issues.

## 3.0.14

UI Toolkit: Fix [#35](https://github.com/TylerTemp/SaintsField/issues/35) float `[MinMaxSlider]` read min value to max value when using input rather than slider.

## 3.0.13

1.   (by [@Lx34r](https://github.com/Lx34r)) Fix foldout display error with tab in Layout Attribute [#33](https://github.com/TylerTemp/SaintsField/pull/33)
2.   Fix [#34](https://github.com/TylerTemp/SaintsField/issues/34) that Unity will dispose the serialized property first before destroy the drawer, leading to errors when drawer is in an array and the target element gets removed.

## 3.0.12

1.  `Button` now allows to have parameters and you can change the value in inspector.
2.  If you have `DOTween` installed without ASMDEF enabled, there will be a popup window to ask you either enable it, or disable SaintsField's DOTween ability.

## 3.0.11

`SaintsInterface` for serializing interface of a `UnityEngine.Object` type (or sub type).

Special thanks for [@dbc](https://stackoverflow.com/users/3744182/dbc)'s [answer in stackoverflow](https://stackoverflow.com/questions/78513347/getgenericarguments-recursively-on-inherited-class-type-in-c?noredirect=1#comment138415538_78513347)

## 3.0.10

Fix in some Unity version (tested on 2022.3.20) a cached struct object can not correctly report the value inside it after changing [#29](https://github.com/TylerTemp/SaintsField/issues/29)

## 3.0.9

1.  Fix `ResourcePath` not work on `ScriptableObject`
2.  UI Toolkit: fix `Layer` won't save the changed value [#28](https://github.com/TylerTemp/SaintsField/issues/28)

## 3.0.8

1.  `SaintsEditor` now have `OnEvent` to bind a method to your custom `UnityEvent`
2.  Fix fallback system broken on generic types [#27](https://github.com/TylerTemp/SaintsField/issues/27)

## 3.0.7

`SaintsEditor` now have `OnButtonClick` to bind a method to a button click event.

## 3.0.6

Fix can not check if a type is a subclass of another generic type, and failed to use the custom drawer. [#23](https://github.com/TylerTemp/SaintsField/issues/23)

## 3.0.5

1.  IMGUI now can fallback to CustomPropertyDrawer of data type (previously only PropertyAttribute drawer)
2.  Add `DOTween` detect using `DOTWEEN` marco added by `DOTween` when setup
3.  UI Toolkit: Fix `DOTweenPlay`, `ParticlePlay` button on Unity before 2022.2 which uses `unityBackgroundScaleMode`

## 3.0.4

1.  `ShowInInspector` now support to show array/list
2.  Fix `ShowInInspector` and some other SaintsEditor tool might not find the correct target in some case (especially inside `SaintsRow`)

## 3.0.3

1.  UI Toolkit: fix `DecoratorDrawer` get drawn more than once.
2.  Add `Enum` support for `ShowIf`/`HideIf`/`EnableIf`/`DisableIf`/`PlayaShowIf`/`PlayaHideIf`/`PlayaEnableIf`/`PlayaDisableIf`
3.  Improve `SaintsArray` so it works more like an actual array.

## 3.0.2

1.  UI Toolkit: fix `AddressableAdress` broken since 3.0.0
2.  UI Toolkit: fix dropdown button incorrect layout (`Dropdown`, `AdvancedDropdown`, `AddressableAdress` etc)
3.  UI Toolkit: allow buttons to wrap if `EnumFlags` has both the `AutoExpand` and `DefaultExpand` as `false`
4.  UI Toolkit: fix `NavMeshAreaMask` incorrect label align.
5.  Addressable tools now can open addressable groups edit window.
6.  AnimatorParams now can open the animator edit window.
7.  Fix `AnimatorParams` for integer type.

## 3.0.1

1.  UI Toolkit: Fix `SaintsEditor` "Script" field not aligned
2.  Fix [Issue 20](https://github.com/TylerTemp/SaintsField/issues/20) that `EnumFlags` check contains for mixed bits, and flip bits when toggling a mixed bit.
3.  UI Toolkit: fix `EnumFlags` layout issue.

## 3.0.0

1.  Completely rewrite UI Toolkit components with `"unity-base-field__aligned"` class. Since this version, UI Toolkit will no longer have the weird label width issue.

    The `UI Toolkit Label Width Fix` function is now disabled and removed.

2.  `TryFixUIToolkit` in `SaintsEditor` is now deprecated.

3.  `[UIToolkit]` (used for label width fixing) attribute is now deprecated

4.  `ShowAboveImage`/`ShowBelowImage` now use `FieldStart` as default align.

5.  IMGUI: fix `PlayaRichLabel` for `SaintsRow`

6.  UI Toolkit: fix `ShowInInspector` won't update values for non-serialized fields

7.  `UnsaintlyEditor` is removed

## 2.4.2

1.  Since this version, UI Toolkit now can property fallback to `CustomPropertyDrawer` of a custom type (previously it only supports to fallback to custom `PropertyAttribute` drawer).

    Note: this feature is only for UI Toolkit. IMGUI does not support this feature.

    Note: combining with `RichLabel`, UI Toolkit will find the first `unity-label` class label which in some case might not be correct. This feature can not be turned off yet. Please report issue if you face any problem.

2.  `SaintsList`/`SaintsArray` fix working with `RichLabel`, fix deep nesting rendering issue.

## 2.3.9

1.  Add `PlayaRichLabel` for array label modification.
2.  Fix callback for `OnChanged`, `RichLabel` etc. sometimes can not get a correct callback parameter filled.

## 2.3.8

*   Add `SaintsArray`, `SaintsList` for nested array/list serialization.
*   IMGUI: Change the logic of how rich text is rendered when the text is long.
*   Fix `AnimatorStateChanged` not excluded Editor fields.

## 2.3.7

*   Add `ParticlePlay`

## 2.3.6

*   Remove a forgotten log in `SaintsEditor` UI Toolkit.
*   Add `PlayaArraySize` which can deal with 0 length array/list.

## 2.3.5

*   Add `ArraySize`
*   UI Toolkit: Fix `ShowInInspector` for property that the equal operation is incorrect and repeatedly destroy and create elements. Fix a UI Toolkit weird bug that can not update values.
*   UI Toolkit: Fix `EnumFlags` icons not display.

## 2.3.4

*   IMGUI: Fixes [#9](https://github.com/TylerTemp/SaintsField/issues/9) a typo that breaks the `AnimatorState`.

## 2.3.3

*   Fixes [#9](https://github.com/TylerTemp/SaintsField/issues/9) `AnimatorState` won't work for sub-state machines.
*   `AnimatorState` now allow class/struct with satisfied fields.
*   Fix `AnimatorState` can not property display an error when the target is not found, or the target has no controller.
*   `AnimatorState` now has a `Edit {yourAnimatorController}...` option to directly open the animator controller.

## 2.3.2

*   Fix `AssetPreview` incorrect time to destroy the preview texture.
*   UI Toolkit: Fix `Dropdown` giving error when working with `RichLabel`.
*   Allow `EnumFlags` to be expanded with `Disabled` state.
*   IMGUI: Fix `EnumFlags` sometimes need click more than once to expand
*   IMGUI: `ReadOnly` (`DisabledIf` etc) now disable the whole field rather than the value field only.
*   `Expandable` now works properly with `ReadOnly` (`DisabledIf` etc):

    *   The toggle will never be disabled
    *   IMGUI: The field will be disabled accordingly. (In UI Toolkit they will not be disabled because of the limitation from Unity)

## 2.3.1

1.  UI Toolkit: fix labelWidth didn't get fixed unless you change the layout (e.g. resize the inspector)
2.  UI Toolkit: fix `AdvancedDropdown` didn't display a label because of last version's fix.
3.  UI Toolkit: `AdvancedDropdown` now use the width of the full field.
4.  UI Toolkit: `AdvancedDropdown` now hide breadcrumbs if it's not a nested list, thus it looks more like a normal dropdown when you use it as a searchable dropdown.
5.  Custom object picker now share the same preview scales between all instances, making it feels more like the Unity's default picker.
6.  Custom object picker preview panel now have a background color to distinct it from the select area.
7.  Custom object picker search field now have a "clean" button. Due to some IMGUI limitation, clicking it will make the input field LOSE focus.

## 2.3.0

Fix the UI Toolkit buggy label width, finally!

1.  UIToolkit: when using a long label, the label will take more space (rather than be truncated in the previous version). Now it behaves the same as UI Toolkit components.
2.  `Scene` attribute now have a "Edit Scenes In Build..." option to directly open the "Build Settings" window where you can change building scenes.
3.  `InputAxis` attribute now have a "Open Input Manager..." option to directly open "Input Manager" tab from "Project Settings" window where you can change input axes.
4.  `SortingLayer` attribute now have a "Edit Sorting Layers..." option to directly open "Sorting Layers" tab from "Tags & Layers" inspector where you can change sorting layers.

As the most bothering issue fixed in UIToolkit, I'm now removing "experimental" from UIToolkit support. If you face any issue, please submit in [Github Issue Page](https://github.com/TylerTemp/SaintsField/issues).

Considering the following labels with UI Toolkit enabled:

```csharp
public string itsALongRideForPeopleWhoHaveNothingToThinkAbout;
public string aBitLongerThanDefault;
public string s;  // short
```

By default (or with `PropertyField` from UI Toolkit), Unity display it as this (it's a IMGUI style even with UI Toolkit on):

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/059bd138-8178-4958-950a-daef7cd6ca9a)

Now, let's apply any UI Toolkit component (except `PropertyField`), it will (surprisingly!) use the modern UI Toolkit flavor label layout:

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/2cdea75f-5a39-46ae-91d2-023f861b593f)

This inconsistency can make your inspector looks sooooooo weird and very funny because of un-aligned fields. This problem is reported to Unity but never got fixed. Considering:

```csharp
// default field with UI Toolkit, Unity will truncate it to IMGUI width, instead of UI Toolkit flavor
public string thereIsSomeGoodNewsForPeopleWhoLoveBadNews;
// UI Toolkit component! Unity will grow the space like UI Toolkit
[UIToolkit] public string weWereDeadBeforeTheShipEvenSank;
// another default, Unity will use the IMGUI style width (some mix of a percent, min-width and caculation result) instead of UI Toolkit
public string myString;
// another UI Toolkit component! Unity will use the UI Toolkit style width (120px) like UI Toolkit
[UIToolkit] public string myUiToolkit;
```

The field indent is a mess, even you're sticking to the UI Toolkit inspector:

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/04303517-fe3d-4c42-992e-cf97f86524ad)

This issue is so difficult to solve, that even OdinInspector does not try to fit it. (Or maybe they just don't care...?)

SaintsField now use some trick to make `PropertyField` label behaves much more like the vanilla UI Toolkit component:

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/a8b90764-7053-4dcc-9af4-5f804f5e12fb)

That means:

1.  Label will by default get 120px width, which is UI Toolkit's default
2.  The space gets grow to fix the label when the label gets longer, which is also UI Toolkit's default
3.  If you have a very looooong label, the value field will be shrank out of view. This is also how UI Toolkit works.

## 2.2.3

1.  Add `[Conditional("UNITY_EDITOR")]` for attributes so it won't be included in your build.
2.  Fix example scene will break the build (if you import it in your project).
3.  Fix `InfoBox` can not get correct callback when it's nested inside an array.
4.  Add `ResourcePath` to get a string path of a resource which allows you to specific required types, and have a custom object picker.

## 2.2.2

1.  `Rate`: no longer frozen the first star if the range starts from 1.
2.  UIToolkit `MinMaxSlider`: incorrect update min/max value when there is an error.
3.  Fix `EnumFlags` IMGUI incorrect height result because Unity will give width=1 during rendering IMGUI for the first time...
    Fix `EnumFlags` incorrect field type checking and did not work inside `Serializable`.
4.  Fix `Rate`, `PropRange`(IMGUI) do not immediately update the value when it's inside a `Serializable`.

## 2.2.1

1.  Add `RequireType`. This attribute allow you to specify the required component or **interface** for a field.
2.  `FieldType` now has a custom object picker window. By default Unity disallow to see an asset with a specific type because of "performance consideration". Ironically, if you directly use a component type instead of a `GameObject`, Unity **WILL** show a correct asset picker. As this can not be "hacked" or "tricked" to let Unity show the correct picker, the custom object picker will allow you to pick a object (e.g. a prefab) with the component you want.

## 2.2.0

1.  Fix [Issue 8](https://github.com/TylerTemp/SaintsField/issues/8) that most attributes in `SaintsField` did NOT looking for the inherited parent target... This includes `PropRange`, `Min`, `Max`, `Dropdown`, `AdvancedDropdown`, `SpriteToggle`, `MaterialToggle`, `ColorToggle`, `RichLabel`, `Above/BelowRichLabel`, `InfoBox`, Buttons etc.
2.  Fix `Dropdown` and `AdvancedDropdown` incorrect parent finding which may lead to incorrect dropdown items.
3.  Most callbacks now can receive the value of the target field. Allowing a suitable required/optional parameter in the callback to make it work.

This update does not break existing APIs, but greatly changed internal logic of property/method finding, so it's a minor version bump.

Special thanks to [ZeroUltra](https://github.com/ZeroUltra) to find this important issue.

## 2.1.13

1.  Fix [issue 7](https://github.com/TylerTemp/SaintsField/issues/7): when Unity uses `NativeProperty` to inject property with native code
    and serialized property, `serializedObject` will still give correct serialized fields, but reflection will not work, making `SaintsEditor`
    failed to display some fields.
2.  Remove default `SaintsEditor` for example scene, so people who imports it (most likely when using `unitypackage`) won't accidentally
    get `SaintsEditor` enabled for the whole project.
3.  Fix a bug that possibly break `rate` in some situation.
4.  IMGUI: fix `SaintsEditor` display an empty `MonoScript` when the target is neither `MonoBehavior` nor `ScriptableObject`.

## 2.1.12

1.  IMGUI: Fix `SaintsRow` incorrect renderer cache when inside a list.
2.  Fix `ReadOnly` will disable the field when there is an error in your callbacks.
3.  Add `EMode` for `ReadOnly`, `EnableIf`, `DisableIf`, `ShowIf`, `HideIf` to specific if editor is playing or not.
4.  **Breaking Changes**:`ReadOnly`, `EnableIf`, `DisableIf`, `ShowIf`, `HideIf` no longer support directValue and groupBy parameters.
5.  `SaintsEditor`: Add `PlayaDisableIf`, `PlayaEnableIf`, `PlayaShowIf`, `PlayaHideIf`

## 2.1.11

1.  Fix [Issue 3](https://github.com/TylerTemp/SaintsField/issues/3) Texture2D can not be destroyed on a GC calling.
2.  UI Toolkit: Fix [Issue 2](https://github.com/TylerTemp/SaintsField/issues/2) incorrect readonly.
3.  Fix `HideIf` inconsistent logic of being opposite of `ShowIf`.
4.  Add `EnableIf`, `DisableIf`

## 2.1.10

1.  Add `SaintsRow` for `Serializable` class/struct to draw Button/Layout/DOTweenPlay for the target field.
2.  Fix `AboveImage`/`BelowImage` gives error instead of display nothing when the SpriteRenderer/Image/RawImage does not have a sprite.

## 2.1.9

1.  `RichLabel`, `AboveRichLabel`, `BelowRichLabel`, `OverlayRichLabel`, `PostFieldRichLabel` now can receive the value and/or the index (if it's in a list/array) in the callback function.
2.  IMGUI: fix incorrect height on first time rendering.
3.  `OnChanged` now can receive the changed value in the callback.
4.  Fix string value incorrect truly check for `ValudateInput` and `InfoBox`
5.  `InfoBox` now will disappear if the callback function returns null as content.
6.  Fix `InfoBox` gives error instead of display nothing when the content is null.
7.  Fix `AboveImage`/`BelowImage` gives error instead of display nothing when the SpriteRenderer/Image/RawImage does not have

## 2.1.8 ##

1.  IMGUI: Fix PropertyField not with `includeChildren: true` and lead to broken `ReferencePicker`
2.  `ValidateInput` now can receive the value and/or the index (if it's in a list/array) in the callback function.

## 2.1.7 ##

1.  Fix `MinMaxSlider` incorrect step.
2.  Fix `ProgressBar` set value is not in real-time in struct type.
3.  UI Toolkit: Fix incorrect image align for `AsssetPreview`, `AboveImage`, `BelowImage`
4.  UI Toolkit: Fix `LeftToggle` not apply the value.

## 2.1.6 ##

1.  UI Toolkit: Fix `MinMaxSlider` incorrect clamp.
2.  UI Toolkit: Fix `MinMaxSlider` difficult to manually input a value because of auto-correction.

## 2.1.5 ##

1.  A better parser for `AdvancedDropdown`. Now you can use `/` to define a sub item.
2.  UI Toolkit: dropdown icon for `AdvancedDropdown` looks better now.
3.  Fix readme about `FindComponent`
4.  `ValidateInput` now support validation callback with parameter of the target field value.
5.  `SaintsEditor` fix a button rendered twice if it's override (or use `new`) in a derived class.
6.  `SaintsEditor`, `ShowInInspector` now will change appearance when value changed for auto property.
7.  `SaintsEditor`, `ShowInInspector` now support to show `null` value with a yellow background.

## 2.1.4 ##

1.  Add `NavMeshAreaMask` to select NavMesh area bitmask for Unity's AI Navigation.
2.  Add `NavMeshArea` to select NavMesh area as name, value or bitmask.
3.  Fix a weird issue that `SaintsEditor` might not find the correct `MonoScript` in Unity 2021

## 2.1.3 ##

1.  Add `GetComponentInParent` / `GetComponentInParents`
2.  `ValidateInput` now also support for `bool` result.
3.  `ValidateInput` now will continuously validate the input rather than check on value changed.
4.  Fix `<label/>` not work in rich text when working with NaughtyAttributes.

## 2.1.2 ##

Add `GetComponentByPath`. Now you can auto sign a component with hierarchy by path, with index filter support.

## 2.1.1 ##

1.  `SaintsEditor` now supports Layout (Foldout, Tab, GropBox, TitledBox etc) to group several fields together
2.  Fix incorrect width condition check for UI Toolkit when trying to fix Unity's labelWidth issue.

## 2.1.0 ##

1.  **Breaking Changes**: rename `UnsaintlyEditor` to `SaintsEditor`
2.  `SatinsEditor` now supports `DOTweenPlay` to preview DOTween without entering play mode
3.  Add `Windows/Saints` menu for quick function toggle
4.  **Breaking Changes**: rename `InfoBox`'s `contentIsCallback` to `isCallback`
5.  **Breaking Changes**: General Buttons rename parameter `buttonLabelIsCallback` to `isCallback`
6.  General Buttons now will use function name as label when you omit the `buttonLabel` parameter

## 2.0.12 ##

1.  Fix `Addressable` broken on last code refactor
2.  UI Toolkit: Fix `Addressable` picker out of view when the item is long

## 2.0.10 ##

1.  IMGUI: Fix `DecoratorDrawer` got drawn more than once because Unity changes the behavior of `PropertyField` in 2022.1+
2.  IMGUI: Fix `Texture2D` resize for Unity 2021.1

## 2.0.9 ##

1.  IMGUI: Fix `Expandable` foldout overlap with label, [Issue#1](https://github.com/TylerTemp/SaintsField/issues/1)
2.  IMGUI: Fix `Expandable` may fail when expand a Unity component
3.  IMGUI: Fix `ReadOnly` did not have `EditorGUI.BeginDisabledGroup`  and `EditorGUI.EndDisabledGroup` in pair

## 2.0.8 ##

1.  Fix `Required` not work on nested case. Remove the limitation on int/float
2.  Fix many attributes didn't find correct parent object and failed on some cases
3.  IMGUI: Fix incorrect height for `InfoBox`
4.  Fix incorrect height when you manually disable UI Toolkit
5.  IMGUI: Fix `Expandable` not fold/expand correctly on array/list
6.  Fix incorrect texture scale function
7.  Fix `AssetPreview` won't scale up when give a bigger width/height value
8.  Change `AssetPreview`'s parameters: `maxWidth`->`width`, `maxHeight`->`height`
9.  UI Toolkit: Fix `AboveImage`/`BelowImage` has empty frame space when scale down

## 2.0.7 ##

Add `ReferencePicker` for Unity's [`SerializeReference`](https://docs.unity3d.com/ScriptReference/SerializeReference.html)

## 2.0.6 ##

1.  Fix `Dropdown` has not sub item for `/` in UI Toolkit
2.  `Dropdown` Allow to disable `/` as a sub item

## 2.0.5 ##

1.  Add `AdvancedDropdown` for UI Toolkit
2.  Fix a issue that when select a value from dropdown, the value is changed internally, but will get actually applied only when you finish inspect current object (like, to inspect another object, close Unity, etc)
3.  Change the logic of finding resources

## 2.0.4 ##

1.  Add `ProgressBar`
2.  Fix `RichLable(null)` not work in IMGUI after the UI Toolkit refactor
3.  Fix `IMGUI` `PropertyScope` not disposed issue
4.  Add color `charcoalGray`, `oceanicSlate`

## 2.0.3 ##

1.  Fix scene out of boundary when you remove a scene from build list
2.  (UI Toolkit) Expandable use `InspectorElement` so it can use a custom editor if you have one
3.  (UI Toolkit) Change all `Toggle` drawer to use `RadioButton` component
4.  (UI Toolkit) Fix `CurveRange` won't allow to set `m_CurveColor` by script
5.  No longer disable IMGUI functions when UI Toolkit is active, to allow Unity (or your custom inspector) to use UI Toolkit or IMGUI when you have both available.

## 2.0.2 ##

1.  When using UI Toolkit mixed with default field with no drawer, now you can add `[UIToolkit]` so `SaintsField` will try to align the label width the same way as UI Toolkit does.
2.  `UnsaintlyEditor` will try to fix the label width issue when using UI Toolkit. If you're using `UnsaintlyEditor`, you do not need the `[UIToolkit]` attribute.

UI Toolkit supports are experimental, you can disable it by adding a custom marco `SAINTSFIELD_UI_TOOLKIT_DISABLE`

## 2.0.1 ##

Fix UI Toolkit breaks old Unity versions.

## 2.0.0 ##

1.  Fix `GameObjectActive` won't save after change active state.
2.  Experimental: support for UI Toolkit (Unity 2022.2+ uses UI Toolkit by default)
3.  Fix `UnsaintlyEditor` incorrect fields order.

## 1.2.3 ##

1.  Add `FindComponent`
2.  Add `ButtonAddOnClick`
3.  Add `UnsaintlyEditor`

## 1.2.2 ##

1.  No longer need `read/write` enabled when using a picture as icon
2.  `AboveImage`/`BelowImage` now will try to get the image from the field when no `name` is given
3.  Change how the scale of `AssetPreview` handled

## 1.2.1 ##

1.  Add `CurveRange`
2.  Add `AdvancedDropdown`
3.  Fix `EColor.Green` incorrect color present
4.  Allow `SAINTSFIELD_ADDRESSABLE_DISABLE` macro to disable `Addressable` related attributes

## 1.2.0 ##

*   Now we supports Unity `2019.1+`!
*   Add `AddressableLabel`. This only works if you have `Addressable` installed in your project.
*   Add `AddressableAddress`. This only works if you have `Addressable` installed in your project.
*   Add `GetScriptableObject`
*   `Expandable` now can be used on anything that is serializable as long as the target can use used by `SerializedObject`, no longer limited to `ScriptableObject`.
*   Fix `Expandable` background covers the fields on Unity 2019.
*   `<color>` label now use the same color as [Unity Rich Label](https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/StyledText.html#ColorNames) plus some extra colors.
*   Fix `clear` color in `RichLabel` actually got white color.
*   Colors name is now case insensitive in `RichLabel`.

## 1.1.3 ##

*   `AnimatorParam` no longer offers `null` value
*   `AnimatorParam` and `AnimatorState` now will try to find the `animator` on current object if the name of `animator` is not set
*   Use standard field picker for `layer` and `tag`
*   Add `LeftToggle`
*   Fix a issue that when using `Scene` with a string without default value, it would display the first item but the actually value is null or empty string.
    Now it will sign the first value on it.
*   Fix a issue that `Scene` will display empty when your scene name starts with an underscore.

## 1.1.2 ##

*   Fix indent for `Expandable`
*   Add `GetComponentInChildren`
*   Add `GetComponent`
*   Add `GetComponentInScene`
*   Add `GetPrefabWithComponent`
*   Add `AddComponent`

## 1.1.1 ##

*   Fix `AboveImage` and `BelowImage` won't scale if the target image is not readable/writeable
*   Fix `AboveImage` and `BelowImage` scale logic
*   Rename `Range` to `PropRange`
*   Fix a bug that the space below the field is calculated incorrectly

## 1.1.0 ##

*   Allow for list/array field
*   `RichLabel` no longer draw a background
*   Massive fix for callbacks that did not use the parent container as the target
*   Fix image cached logic for `AssetPreview` and `AboveImage`/`BelowImage`
*   Fix `Dropdown` when you put it on a field of a `struct`
*   Now you can use `RichLabel` to override child field of an array/list

The core of how `Attribute`s are discovered is now changed. This version should be compatible with old ones, but in case I pumped the minor version number to `1`.

## 1.0.9 ##

*   Add `EnumFlags`
*   Fix a issue that `OnValueChanged` will get called when no change happens at all.

## 1.0.8 ##

*   Add `AboveImage`, `BelowImage`
*   Add `EAlign` for `AssetPreview`
*   Fix scale for `AssetPreview`
*   Add `Range`
*   Fix an issue that editor scripts will get build and lead to a build error

## 1.0.7 ##

*   Add `OverlayRichLabel`
*   Add `PostFieldRichLabel`

## 1.0.6 ##

Add `InputAxisAttribute`

## 1.0.5 ##

1.  Add `RateAttribute` for rating stars.
2.  Fix `ValidateInputAttribute` won't call the validator the first time it renders.
3.  Fix an indent issue
