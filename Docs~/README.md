## General Attributes ##

### Label & Text ###

#### `LabelText` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Change the label text of a field. (To change element label of an array/list, use `FieldLabelText` instead.)

Parameters:

*   `string richTextXml` the rich text xml for the label. Supported tag:

    *   All Unity rich label tag, like `<color=#ff0000>red</color>`
    *   `<icon=path/to/image.png />` for icon
    *   `<label />` for current field name
    *   `<field />`, `<field.subField/>`, `<field.subField=formatControl />` read the value from the field first, if tag has sub-field, continue to read, then use `string.Format` if there is a `formatControl`. See the example below.
    *   `<container.Type />` for the class/struct name of the container of the field
    *   `<container.Type.BaseType />` for the class/struct name of the field's container's parent
    *   `<index />`, `<index=formatControl />` for the index if the target is an array/list

    Note about format control:

    *   If the format contains `{}`, it will be used like a `string.Format`. E.g. `<field.subField=(--<color=red>{0}</color>--)/>` will be interpreted like `string.Format("(--<color=red>{0}</color>--)", this.subField)`.
    *   Otherwise, it will be rewritten to `{0:formatControl}`. E.g., `<index=D4/>` will be interpreted like `string.Format("{0:D4}", index)`.

    `null` means no label

    for `icon`, it will search the following path:

    *   `"Assets/Editor Default Resources/SaintsField/"`  (You can override things here)
    *   `"Assets/SaintsField/Editor/Editor Default Resources/SaintsField/"` (this is most likely to be when installed using `unitypackage`)
    *   `"Packages/today.comes.saintsfield/Editor/Editor Default Resources/SaintsField/"` (this is most likely to be when installed using `upm`)
    *   `Assets/Editor Default Resources/`, then fallback to built-in editor resources by name (using [`EditorGUIUtility.Load`](https://docs.unity3d.com/ScriptReference/EditorGUIUtility.Load.html))

    You can also use Unity Editor's built-in icons. See [UnityEditorIcons](https://github.com/nukadelic/UnityEditorIcons). e.g. `<icon=d_AudioListener Icon/>`

    for `color`, you can use `Tools` - `Saints Field` - `EColor Preview` to view all the pre-set colors. It supports:

    *   Standard [Unity Rich Label](https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/StyledText.html#ColorNames) colors:

        `aqua`, `black`, `blue`, `brown`, `cyan`, `darkblue`, `fuchsia`, `green`, `gray`, `grey`, `lightblue`, `lime`, `magenta`, `maroon`, `navy`, `olive`, `orange`, `purple`, `red`, `silver`, `teal`, `white`, `yellow`

    *   Standard [Unity Pre-Set Color Presets](https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Color.html) (Unity 6.2 as a reference), e.g. `darkViolet`, `hotPink`

    *   Some extra colors from [NaughtyAttributes](https://github.com/dbrizov/NaughtyAttributes/blob/master/Assets/NaughtyAttributes/Scripts/Core/Utility/EColor.cs) & UI Toolkit:

        `clear`, `pink`, `indigo`, `violet`, `charcoalGray`, `oceanicSlate`

    *   html color which is supported by [`ColorUtility.TryParseHtmlString`](https://docs.unity3d.com/ScriptReference/ColorUtility.TryParseHtmlString.html), like `#RRGGBB`, `#RRGGBBAA`, `#RGB`, `#RGBA`

    ![color_list](https://github.com/user-attachments/assets/d913d142-3ef8-4744-a2c3-7d9eaef6157d)

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `bool isCallback=false` (Depreacted, use `$` with "richTextXml" instead)

    if it's a callback (a method/property/field)

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[LabelText("<color=lime>It's Labeled!")]
public List<string> myList;

[LabelText("$" + nameof(MethodLabel))]
public string[] myArray;

private string MethodLabel(string[] values)
{
    return $"<color=green><label /> {string.Join("", values.Select(_ => "<icon=star.png />"))}";
}
```

![LablText](https://github.com/TylerTemp/SaintsField/assets/6391063/fbc132fc-978a-4b35-9a69-91fcb72db55a)

Example of using `<field />` to display field value/propery value:

```csharp
using SaintsField;

public class SubField : MonoBehaviour
{
    [SerializeField] private string _subLabel;

    public double doubleVal;
}

[Separator("Field")]
// read field value
[LabelText("<color=lime><field/>")] public string fieldLabel;
// read the `_subLabel` field/function from the field
[LabelText("<field._subLabel/>"), GetComponentInChildren, Expandable] public SubField subField;
// again read the property
[LabelText("<color=lime><field.gameObject.name/>")] public SubField subFieldName;

[Separator("Field Null")]
// not found target will be rendered as empty string
[LabelText("<field._subLabel/>")] public SubField notFoundField;
[LabelText("<field._noSuch/>"), GetComponentInChildren] public SubField notFoundField2;

[Separator("Formatter")]
// format as percent
[LabelText("<field=P2/>"), PropRange(0f, 1f)] public float percent;
// format `doubleVal` field as exponential
[LabelText("<field.doubleVal=E/>")] public SubField subFieldCurrency;
```

[![video](https://github.com/user-attachments/assets/dc65d897-fcbf-4a40-b4aa-d99a8a4975a7)](https://github.com/user-attachments/assets/a6d93600-500b-4a0e-bf2d-9f2e8fb8bc32)

Example of quoted fancy formatting:

```csharp
[LabelText("<field=\">><color=yellow>{0}</color><<\"/> <index=\"[<color=blue>>></color>{0}<color=blue><<</color>]\"/>")]
public string[] sindices;
```

![Image](https://github.com/user-attachments/assets/8232e42e-21ec-43ec-92c3-fbfeaebe4de1)



#### `FieldLabelText` ####

Like `LabelText`, but it can be applied to an array/list to change the element label (instead of the label of array/list itself)

1.  Ensure you make it a callback: `isCallback=true`, or the `richTextXml` starts with `$`
2.  It'll pass the element value and index to your function
3.  Return the desired label content from the function

Here is an example of using on an array:

```csharp
using SaintsField;

[FieldLabelText("$" + nameof(ArrayLabels))]
public string[] arrayLabels;

// if you do not care about the actual value, use `object` as the first parameter
private string ArrayLabels(object _, int index) => $"<color=pink>[{(char)('A' + index)}]";
```

![label_array](https://github.com/TylerTemp/SaintsField/assets/6391063/232da62c-9e31-4415-a09a-8e1e95ae9441)

#### `NoLabel` ####

Hide the label for the field. When using on an array/list, hide label for every element.

`[NoLabel]` is a shortcut for `[FieldLabelText(null)]`

Note: `NoLabel` does not work with `ShowInInspector`. Use `LabelText(null)` instead.

```csharp
[NoLabel] [ProgressBar(0, 100)] public int mp;
[NoLabel] [PairsValueButtons("<icon=lightMeter/greenLight/>", true, "<icon=lightMeter/redLight/>", false)] public bool allowed;

[Serializable, Flags]
public enum Direction
{
    [InspectorName("↑")]
    Up = 1,
    [InspectorName("→")]
    Right = 1 << 1,
    [InspectorName("↓")]
    Down = 1 << 2,
    [InspectorName("←")]
    Left = 1 << 3,
}

[NoLabel] [EnumToggleButtons] public Direction direction;

[NoLabel] [GetInChildren] public Transform[] transArray;
```

![](https://github.com/user-attachments/assets/b5093a16-7b55-4d49-bd28-2e3726d213e8)

#### `AboveText` / `BelowText` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Like `LabelLabel`, but it's rendered above/below the field in full width of view instead.

It can also be applied on a class/struct, which can act like a class/struct comment

Parameters:

*   `string content` the content to show. If it starts with `$`, then a callback/propery/field value is used. When a callback gives null or empty string, the label will be hidden.
    For `AboveText` the default value for this parameter is `"<color=gray><label/>"`. For `BelowText` this parameter is required.
*   `float paddingLeft=4`, `float paddingRight=0`: add pading space for content

```csharp
using SaintsField;
using SaintsField.Playa;

[AboveText("<color=gray>-- Above --")]
[AboveText("$" + nameof(dynamicContent))]
[AboveText("$" + nameof(dynamicContent))]
[BelowText("<color=gray>-- Below --")]
public string[] s;

[Space(20)]
public string dynamicContent;
```

![Image](https://github.com/user-attachments/assets/5c29a43b-7276-488a-98fa-da133e77edc4)

Example of using on a class/struct like a comment:

```csharp
using SaintsField;
using SaintsField.Playa;

[AboveText("<color=gray>This is a class message")]
[AboveText("$" + nameof(dynamicContent))]
public class ClassAboveTextExample : MonoBehaviour
{
    [ResizableTextArea]
    public string dynamicContent;

    [Serializable]
    [AboveText("<color=gray>--This is a struct message--")]
    public struct MyStruct
    {
        public string structString;
    }

    public MyStruct myStruct;
}
```

![Image](https://github.com/user-attachments/assets/de9e6bf2-5e7b-4a4a-92f5-66801984544e)

#### `CompText` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Draw text at the top of a component inspector, before the Script field.

This uses the same rich text and callback behavior as `AboveText`, but is intended for component-level messages that should always stay at the top of the component inspector.

Parameters:

*   `string content` the content to show. If it starts with `$`, then a callback/propery/field value is used. When a callback gives null or empty string, the label will be hidden.
*   `float paddingLeft=4`, `float paddingRight=0`: add pading space for content

```csharp
using SaintsField;

[CompText("<color=gray>This text is always at the top of this component")]
[CompText("$" + nameof(dynamicContent))]
public class CompTextExample : MonoBehaviour
{
    [ResizableTextArea]
    public string dynamicContent;
}
```

![](https://github.com/user-attachments/assets/2459da74-6538-46d4-a393-65adb658e52e)

#### `FieldAboveText` / `FieldBelowText` ####

Like `AboveText` /  `BelowText`, but it can be applied to an array/list to draw text above/below each element (instead of the label of array/list itself)

Using on a single field, it can show text on field like `AboveText` / `BelowText` does. Useful if you can not enable `SaintsEditor`

*   `string|null richTextXml` Same as `LabelText`
*   `bool isCallback=false` Same as `LabelText`
*   `string groupBy = ""` See `GroupBy` section
*   Allow Multiple: Yes

```csharp
using SaintsField;

[FieldAboveText("<color=DodgerBlue>┌<field/></color> at [<index/>]")]
[FieldBelowText("$" + nameof(GetAboveText))]
public string[] lis;

private string GetAboveText(string value, int index)
{
    bool isEven = index % 2 == 0;
    return isEven ? $"<color={EColor.SoftRed}>└Event" : $"<color={EColor.HotPink}>└Odd";
}

[FieldAboveText("Can also be used on single fields: <label/>(raw value)=<field/>")]
[FieldBelowText("$" + nameof(singleField))]  // callback, as parsed value
public string singleField;
```

![full_width_label](https://github.com/user-attachments/assets/f9837146-f853-4a22-a0e0-4365d4ff3251)

#### `OverlayText` ####

Like `TextLabel`, but it's rendered on top of the field.

Only supports string/number type of field. Does not work with any kind of `TextArea` (multiple line) and `Range`.

Using on an array/list will apply to every element (instead of the array/list itself).

Parameters:

*   `string richTextXml` the content of the label, or a property/callback. Supports tags like `LabelText`

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `bool isCallback=false` if true, the `richTextXml` will be interpreted as a property/callback function, and the string value / the returned string value (tag supported) will be used as the label content
*   `float padding=5f` padding between your input and the label. Not work when `end=true`
*   `bool end=false` when false, the label will follow the end of your input. Otherwise, it will stay at the end of the field.
*   `string GroupBy=""` this is only for the error message box.
*   Allow Multiple: No

```csharp
using SaintsField;

[OverlayText("<color=grey>km/s")] public double speed = double.MinValue;
[OverlayText("<icon=eye.png/>")] public string text;
[OverlayText("<color=grey>/int", padding: 1)] public int count = int.MinValue;
[OverlayText("<color=grey>/long", padding: 1)] public long longInt = long.MinValue;
[OverlayText("<color=grey>suffix", end: true)] public string atEnd;
```

![overlay_rich_label](https://github.com/TylerTemp/SaintsField/assets/6391063/bd85b5c8-3ef2-4899-9bc3-b9799e3331ed)

#### `EndText` ####

Like `LabelText`, but it's rendered at the end of the field.

Parameters:

*   `string richTextXml` the content of the label, or a property/callback. Supports tags like `LabelText`

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `bool isCallback=false` if true, the `richTextXml` will be interpreted as a property/callback function, and the string value / the returned string value (tag supported) will be used as the label content
*   `float padding=5f` padding between the field and the label.
*   `string show=null` control the visibility. Show by default. Supports upwalk/downwalk
*   `string GroupBy=""` this is only for the error message box.
*   AllowMultiple: Yes

```csharp
using SaintsField;

[EndText("<color=grey>km/s")] public float speed;
[EndText("<icon=eye.png/>", padding: 0)] public GameObject eye;
[EndText("$" + nameof(TakeAGuess))] public int guess;

public string TakeAGuess()
{
    if(guess > 20)
    {
        return "<color=red>too high";
    }

    if (guess < 10)
    {
        return "<color=blue>too low";
    }

    return "<color=green>acceptable!";
}
```

![post_field_rich_label](https://github.com/TylerTemp/SaintsField/assets/6391063/bdd9446b-97fe-4cd2-900a-f5ed5f1ccb56)


#### `InfoBox`/`BelowInfoBox` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Draw an info box above/below the field.

It can also be directly applied on a class/struct definition, to act like a comment.

*   `string content`

    The content of the info box.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `EMessageType messageType=EMessageType.Info`

    Message icon. Options are

    *   `None`
    *   `Info`
    *   `Warning`
    *   `Error`

*   `string show=null`

    a callback name or property name for show or hide this info box.

*   `bool isCallback=false`

    if true, the `content` will be interpreted as a property/callback function.

    If the value (or returned value) is a string, then the content will be changed

    If the value is `(EMessageType messageType, string content)` then both content and message type will be changed

*   `bool below=false`

    Draw the info box below the field instead of above

*   `string groupBy=""` See `GroupBy` section

*   AllowMultiple: Yes

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[InfoBox("Please Note: special label like <icon=star.png/> only works for <color=lime>UI Toolkit</color> <color=red>(not IMGUI)</color> in InfoBox.")]
[BelowInfoBox("$" + nameof(DynamicFromArray))]  // callback
public string[] strings = {};

public string dynamic;

private string DynamicFromArray(string[] value) => value.Length > 0? string.Join("\n", value): "null";

[InfoBox("MethodWithButton")]
[Button("Click Me!")]
[BelowInfoBox("GroupExample", groupBy: "group")]
[BelowInfoBox("$" + nameof(dynamic), groupBy: "group")]
public void MethodWithButton()
{
}

[InfoBox("Method")]
[BelowInfoBox("$" + nameof(dynamic))]
public void Method()
{
}
```

![image](https://github.com/user-attachments/assets/81d82ee4-4f8d-4ae3-bae5-dcb13d3af7c5)

Example of using on a class/struct definition like a data comment:

```csharp
using SaintsField;
using SaintsField.Playa;

[InfoBox("This is a class message", EMessageType.None)]
[InfoBox("$" + nameof(dynamicContent))]
public class ClassInfoBoxExample : MonoBehaviour  // The info box will show in inspector wherever you attach this component
{
    public string dynamicContent;

    [Serializable]
    [InfoBox("This is a struct message")]
    public struct MyStruct  // The info box will show at first row wherever you use this struct
    {
        public string structString;
    }

    public MyStruct myStruct;
}
```

![Image](https://github.com/user-attachments/assets/70a8613e-e17f-4463-8653-a6500b9e757f)

#### `CompInfoBox` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Draw an info box at the top of a component inspector, before the Script field.

This uses the same rich text and callback behavior as `InfoBox`, but is intended for component-level messages that should always stay at the top of the component inspector.

Parameters:

*   `string content`

    The content of the info box.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `EMessageType messageType=EMessageType.Info`

    Message icon. Options are

    *   `None`
    *   `Info`
    *   `Warning`
    *   `Error`

*   `string show=null`

    a callback name or property name for show or hide this info box.

```csharp
using SaintsField;

[CompInfoBox("This info box is always at the top of this component", EMessageType.None)]
[CompInfoBox("$" + nameof(dynamicContent))]
public class CompInfoBoxExample : MonoBehaviour
{
    [ResizableTextArea]
    public string dynamicContent;
}
```

![](https://github.com/user-attachments/assets/5c6cfb53-98af-4276-be27-9364848d71c1)

#### `FieldInfoBox`/`FieldBelowInfoBox` ####

Draw an info box above/below the field.

Unlike `InfoBox`, use this on an array/list, the box will be applied to every element (instead of the array/list itself).

*   `string content`

    The content of the info box.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `EMessageType messageType=EMessageType.Info`

    Message icon. Options are

    *   `None`
    *   `Info`
    *   `Warning`
    *   `Error`

*   `string show=null`

    a callback name or property name for show or hide this info box.

*   `bool isCallback=false`

    if true, the `content` will be interpreted as a property/callback function.

    If the value (or returned value) is a string, then the content will be changed

    If the value is `(EMessageType messageType, string content)` then both content and message type will be changed

*   `bool below=false`

    Draw the info box below the field instead of above

*   `string groupBy=""` See `GroupBy` section

*   AllowMultiple: Yes

`BelowInfoBox` is a shortcut for `[InfoBox(..., below: true)]`

```csharp
using SaintsField;

[field: SerializeField] private bool _show;

[Space]
[FieldInfoBox("Hi\nwrap long line content content content content content content content content content content content content content content content content content content content content content content content content content", EMessageType.None)]
[FieldBelowInfoBox("$" + nameof(DynamicMessage), EMessageType.Warning)]
[FieldBelowInfoBox("$" + nameof(DynamicMessageWithIcon))]
[FieldBelowInfoBox("Hi\n toggle content ", EMessageType.Info, nameof(_show))]
public bool _content;

private (EMessageType, string) DynamicMessageWithIcon => _content ? (EMessageType.Error, "False!") : (EMessageType.None, "True!");
private string DynamicMessage() => _content ? "False" : "True";
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/c96b4b14-594d-4bfd-9cc4-e53390ed99be)](https://github.com/TylerTemp/SaintsField/assets/6391063/03ac649a-9e89-407d-a59d-3e224a7f84c8)

#### `Separator`/`BelowSeparator` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Draw text, separator, spaces for field/property/button/layout/class/struct on above / below with rich text & dynamic text support.

Parameters:

*   `string title=null` display a title. `null` for no title, only separator.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `EColor color=EColor.Gray` color for the title and the separator
*   `EAlign eAlign=EAlign.Start` how the title is positioned, options are:
    *   `EAlign.Start`
    *   `EAlign.Center`
    *   `EAlign.End`
*   `bool isCallback=false` when `true`, use `title` as a callback to get a dynamic title
*   `int space=0` leave some space above or below the separator, like what `Space` does.
*   `bool below=false` when `true`, draw the separator below the field.

```csharp
[Separator("Separator", EAlign.Center)]
public string separator;

[Separator("Left", EAlign.Start)] public string left;

[Separator("$" + nameof(right), EAlign.End)]
public string right;

[Separator(20)]
[Separator("Space 20")]
public string[] arr;

[Separator("End", below: true)] public string end;
```

![image](https://github.com/user-attachments/assets/7aaee07a-d8f5-4b13-a166-157df57e9d3d)

Using it with `Layout`, you can create some fancy appearance:

```csharp
[LayoutStart("Equipment", ELayout.TitleBox)]

[LayoutStart("./Head")]
[Separator("Head", EAlign.Center)]
public string st;
[LayoutCloseHere]
public MyStruct inOneStruct;

[LayoutStart("./Upper Body")]

[InfoBox("Note：left hand can be empty, but not right hand", EMessageType.Warning)]

[LayoutStart("./Horizontal", ELayout.Horizontal)]

[LayoutStart("./Left Hand")]
[Separator("Left Hand", EAlign.Center)]
public string g11;
public string g12;
public MyStruct myStruct;
public string g13;

[LayoutStart("../Right Hand")]
[Separator("Right Hand", EAlign.Center)]
public string g21;
[LabelText("<color=lime><label/>")]
public string g22;
[LabelText("$" + nameof(g23))]
public string g23;

public bool toggle;
```

![image](https://github.com/user-attachments/assets/792960eb-50eb-4a26-b563-37282c20a174)

Use it on a class to get a class default seperator. This is useful for inherent.

```csharp
// AbsSepMono.cs
[BelowSeparator("Inherent Fields of <color=brown><container.Type/>", EColor.Brown, EAlign.Center)]
[BelowSeparator(10)]
public abstract class AbsSepMono : SaintsMonoBehaviour
{
    public string absField1;
    public string absField2;
}

// ChildSepMono.cs
[Separator("Begin of <container.Type/>", EAlign.Center)]
public class ChildSepMono : AbsSepMono
{
    public string childField;
}
```

![](https://github.com/user-attachments/assets/8701a114-5923-4ca4-867f-30ab01f43f9a)

#### `FieldSeparator` / `FieldBelowSeparator` ####

> [!TIP]
> Only use this if you can not enable `SaintsEditor`

Draw text, separator, spaces for field on above / below with rich text & dynamic text support.
Using on an array will apply to every element (instead of the array/list itself).

Parameters:

*   `string title=null` display a title. `null` for no title, only separator.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `EColor color=EColor.Gray` color for the title and the separator
*   `EAlign eAlign=EAlign.Start` how the title is positioned, options are:
    *   `EAlign.Start`
    *   `EAlign.Center`
    *   `EAlign.End`
*   `bool isCallback=false` when `true`, use `title` as a callback to get a dynamic title
*   `int space=0` leave some space above or below the separator, like what `Space` does.
*   `bool below=false` when `true`, draw the separator below the field.

```csharp
using SaintsField;

[Space(50)]

[FieldSeparator("Start")]
[FieldSeparator("Center", EAlign.Center)]
[FieldSeparator("End", EAlign.End)]
[FieldBelowSeparator("$" + nameof(Callback))]
public string s3;
public string Callback() => s3;

[Space(50)]

[FieldSeparator]
public string s1;

[FieldSeparator(10)]  // this behaves like a space
[FieldSeparator("[ Hi <color=LightBlue>Above</color> ]", EColor.Aqua, EAlign.Center)]
[FieldBelowSeparator("[ Hi <color=Silver>Below</color> ]", EColor.Brown, EAlign.Center)]
[FieldBelowSeparator(10)]
public string hi;

[FieldBelowSeparator]
public string s2;
```

![image](https://github.com/user-attachments/assets/ae7f5eae-d94f-4cb3-88dc-8250a4e0a4ec)

This is very useful when you what to separate parent fields from the inherent:

```csharp
using SaintsField;

public class SeparatorParent : MonoBehaviour
{
    [BelowSeparator("End Of <b><color=Aqua><container.Type/></color></b>", EAlign.Center, space: 10)]
    public string parent;
}

public class SeparatorInherent : SeparatorParent
{
    public string inherent;
}
```

![image](https://github.com/user-attachments/assets/2f6e369d-1260-4379-9504-6036fb89e15b)

#### `SepTitle` ####

A separator with text. This is a decorator type attribute, which means used on list/array will draw itself above the list/array (not above each element of list/array).

*   `string title=null` display a title. `null` for no title, only separator.

    UI Toolkit: support rich labels except `<field/>` & `<container/>` tag.

    IMGUI: only support unity standard rich labels

*   `EColor color=EColor.Gray` color for the title and the separator
*   `EAlign eAlign=EAlign.Start` how the title is positioned, options are:
    *   `EAlign.Start`
    *   `EAlign.Center`
    *   `EAlign.End`
*   `int space=0` leave some space above or below the separator, like what `Space` does.

```csharp
using SaintsField;

[SepTitle("Separate Here", EColor.Pink)]
public string content1;

[SepTitle(EColor.Green)]
public string content2;
```

![sep_title](https://github.com/TylerTemp/SaintsField/assets/6391063/55e08b48-4463-4be3-8f87-7afd5ce9e451)

#### `GUIColor` ####

Change the color of the field.

**Override**:

*   `GUIColor(EColor eColor, float alpha = 1f)`

    Use `EColor` with custom alpha value

*   `GUIColor(string hexColorOrCallback)`

    Use hex color which starts with `#`, or use a callback, to get the color

*   `GUIColor(float r, float g, float b, float a = 1f)`

    Use rgb/rgba color (0-1 range)

```csharp
// EColor + alpha
[GUIColor(EColor.Cyan, 0.9f)] public int intField;
// Hex color
[GUIColor("#FFC0CB")] public string[] stringArray;
// rgb/rgba
[GUIColor(112 / 255f, 181 / 255f, 131 / 255f)]
public GameObject lightGreen;
[GUIColor(0, 136 / 255f, 247 / 255f, 0.3f)]
public Transform transparentBlue;

// Dynamic color of field
[GUIColor("$" + nameof(dynamicColor)), Range(0, 10)] public int rangeField;
public Color dynamicColor;

// Dynamic color of callback. `$` can be omitted
[GUIColor(nameof(DynamicColorFunc)), TextArea] public string textArea;
private Color DynamicColorFunc() => dynamicColor;

// validation
[GUIColor("$" + nameof(ValidateColor))]
public int validate;

private Color ValidateColor()
{
    const float c = 207 / 255f;
    return validate < 5 ? Color.red : new Color(c, c, c);
}
```

[![video](https://github.com/user-attachments/assets/94c1aab5-e606-411b-b87b-6e98e632c579)](https://github.com/user-attachments/assets/9ce32483-17f9-4166-b878-f8e067761ca3)

It works with `ShowInInspector`, `Button`, `InfoBox`, etc. too:

```csharp
[GUIColor(EColor.Gold)]
[InfoBox("This is colored gold using <b><u><color=white>GUIColor</color></u></b> attribute.")]
[Button]
private void ButtonGold(){}

[ShowInInspector]
[GUIColor("#00FF00")]
private int _greenInt = 42;

[ShowInInspector]
[GUIColor(EColor.Burlywood)]
private int Calc([PropRange(0,  10)] int v) => v + Random.Range(1, 9) * 100;

[ShowInInspector]
[GUIColor("$" + nameof(GetColor))]
[InfoBox("Dynamic callback")]
private DateTime _dt;

private byte _color255;

private Color GetColor()
{
    _color255 = (byte)((_color255 + 10) % 256);
    byte r = (byte)(_color255 * 1 % 256);
    byte g = (byte)((_color255 * 2 + 100) % 256);
    byte b = (byte)((_color255 * 3 + 100) % 256);
    return new Color32(r, g, b, 255);
}
```

[![video](https://github.com/user-attachments/assets/c2ae3a3f-b71d-464e-8d1a-05e39998501b)](https://github.com/user-attachments/assets/08b1b6ff-3816-42a1-b3ee-73f571a2a856)

(UI Toolkit implementation code is partly from [EditorAttributes](https://github.com/v0lt13/EditorAttributes/),
go give a star to them!)

### Button ###

#### `Button` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Draw a button for a function. 
*   If the method have arguments (required or optional), it'll draw inputs for these arguments. 
*   If the method have a return value, the result will also be shown.
*   If the method returns `IEnumerator`, it will wait that enumerator with a progress bar, and allow you to cancel in the middle
*   If the method returns `async Task`, `async UniTask`, it will execute the task until it finishs or errors out
*   If the method returns `async Task<T>`, `async UniTask<T>`, apon completed, the returned value will be displayed
*   If any error happends, and Error box with info will display

*   `string buttonLabel = null` the button label. If null, it'll use the function name. If it starts with `$`, use a callback or field value as the label.
    Rich text is supported.
*   `bool hideReturnValue = false` do not display the returned value.

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

public string dynamicLabel;

[Button("$" + nameof(dynamicLabel))]
private void ButtonWithDynamicLabel()
{
}

[Button("Normal <icon=star.png/>Button Label")]
private void ButtonWithNormalLabel()
{
}

[Button]
private void ButtonWithoutLabel()
{
}
```

![image](https://github.com/user-attachments/assets/54c4d9c1-9309-4a1d-b5e3-f9f69be88305)

Example with arguments:

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[Button]
private void OnButtonParams(UnityEngine.Object myObj, int myInt, string myStr = "hi")
{
    Debug.Log($"{myObj}, {myInt}, {myStr}");
}
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/7a79ed1f-e227-4cf4-8885-e2ea81f4df3a)

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[Button]  // Display the returned value when clicked
private int AddCalculator(int a, int b) => a + b;

[GetComponentInChildren] public GameObject[] goLis;

private class ResultClass
{
    public GameObject Go;
}

[Button]  // A struct, class, UnityObject return type is supported too
private ResultClass ReturnClass(int v) => new ResultClass
{
    Go = goLis[v % goLis.Length]
};

[Button(hideReturnValue: true)]  // Hide the returned value
private int ReturnIgnored() => Random.Range(0, 100);
```

[![video](https://github.com/user-attachments/assets/8632fa84-2e69-46c2-aa1a-8cb247b3888f)](https://github.com/user-attachments/assets/b56f05a2-590f-4683-8b81-2ff4998c4578)

You can use `IEnumerator` for async calling.

If the yield type is `WaitForSeconds`/`AsyncOperation`, a countdown progress bar will display.

If the yield type is `AsyncOperation`, a progress bar will display.


```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[Button]
private void NormalFunc()
{

}
[Button]
private void ErrorFunc()
{
    throw new Exception("Stop There!");
}

[Button]
private IEnumerator IEFunc()
{
    yield return new WaitForSeconds(4);  // Note: Pausing the editor will NOT pause this enumerator
}

[Button]
private IEnumerator IEFuncError()
{
    yield return new WaitForSecondsRealtime(2);  // same as WaitForSeconds
    throw new Exception("Stop There!");
}

[ShowInInspector] private bool _waitUntilMe;

[Button]
private IEnumerator WaitUntilChecked()
{
    yield return new WaitUntil(() => _waitUntilMe);
}

[ShowInInspector] private bool _waitWhileMe = true;

[Button]
private IEnumerator WaitWhileChecked()
{
    yield return new WaitWhile(() => _waitWhileMe);
}

[ResourcePath(EStr.Resource, typeof(GameObject))]
public string res;

[Button]  // Loader using `AsyncOperation` is supported
private IEnumerator AsyncOp()
{
    AsyncOperation op = Resources.LoadAsync(res);
    yield return op;
    Debug.Log("DONE");
}
```

[![video](https://github.com/user-attachments/assets/dc39b75a-2f40-4518-a1a9-bef5a59f1455)](https://github.com/user-attachments/assets/87900181-8c17-42f5-a050-01f9a945ff94)

You can use `async Task`, `async Task<T>`, `async UniTask`, `async UniTask<T>` to execute colored function.

(If you installed UniTask by UnityPackage, please manually add `SAINTSFIELD_UNITASK` marco to enable this function)

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[Button]
private async Task AsyncVoid()
{
    Debug.Log("Async start");
    await Task.Delay(1000);
    Debug.Log("Async end");
}

[Button]
private async Task<int> AsyncWithInt()
{
    Debug.Log("Async start");
    await Task.Delay(1000);
    Debug.Log("Async end");
    return 100;
}

[ShowInInspector] private bool _uniTaskUntil;

[Button]
private async UniTask AsyncUniTaskBase()
{
    Debug.Log("Async start");
    // await UniTask.Yield();
    await UniTask.WaitUntil(() => _uniTaskUntil);
    // throw new Exception("xx");
    Debug.Log("Async end");
}

[Button]
private async UniTask<string> AsyncUniTaskValue()
{
    Debug.Log("Async start");
    // await UniTask.Yield();
    await UniTask.WaitUntil(() => _uniTaskUntil);
    // throw new Exception("xx");
    return "fine";
}
```

[![video](https://github.com/user-attachments/assets/52fe1e31-368f-495e-b336-6ec5822af7ca)](https://github.com/user-attachments/assets/eb4db4f5-5ffc-4254-8cde-cf16217b4790)

#### `AboveButton`/`BelowButton`/`PostFieldButton` ####

There are 3 general buttons:

*   `AboveButton` will draw a button on above
*   `BelowButton` will draw a button on below
*   `PostFieldButton` will draw a button at the end of the field

All of them have the same arguments:

*   `string funcName`

    called when you click the button

*   `string buttonLabel=null`

    label of the button, support tags like `LabelText`. `null` means using function name as label.

    If it starts with `$`, the leading `$` will be removed and `isCallback` will be set to `true`. Use `\$` to escape the starting `$`.

*   `bool isCallback = false`

    a callback or property name for button's label, same as `LabelText`

*   `bool hideReturnValue=false`

    When `true`, if the function has return value, the returned value will not be displayed

*   `string groupBy = ""`

    See `GroupBy` section. Does **NOT** work on `PostFieldButton`

*   Allow Multiple: Yes

Note: Compared to `Button` in `SaintsEditor`, these buttons can receive the value of the decorated field, and will not get parameter drawers.

About the function been called:

*   If the method returns `IEnumerator`, it will wait that enumerator with a progress bar, and allow you to cancel in the middle
*   If the method returns `async Task`, `async UniTask`, it will execute the task until it finishs or errors out
*   If the method returns `async Task<T>`, `async UniTask<T>`, apon completed, the returned value will be displayed
*   If any error happends, and Error box with info will display

```csharp
using SaintsField;

[SerializeField] private bool _errorOut;

[field: SerializeField] private string _labelByField;

[AboveButton(nameof(ClickErrorButton), nameof(_labelByField), true)]
[AboveButton(nameof(ClickErrorButton), "Click <color=green><icon='eye.png' /></color>!")]
[AboveButton(nameof(ClickButton), "$" + nameof(GetButtonLabel), groupBy: "OK")]
[AboveButton(nameof(ClickButton), "$" + nameof(GetButtonLabel), groupBy:  "OK")]

[PostFieldButton(nameof(ToggleAndError), nameof(GetButtonLabelIcon), true)]

[BelowButton(nameof(ClickButton), "$" + nameof(GetButtonLabel), groupBy: "OK")]
[BelowButton(nameof(ClickButton), "$" + nameof(GetButtonLabel), groupBy: "OK")]
[BelowButton(nameof(ClickErrorButton), "Below <color=green><icon='eye.png' /></color>!")]
public int _someInt;

private void ClickErrorButton() => Debug.Log("CLICKED!");

private string GetButtonLabel() =>
    _errorOut
        ? "Error <color=red>me</color>!"
        : "No <color=green>Error</color>!";

private string GetButtonLabelIcon() => _errorOut
    ? "<color=red><icon='eye.png' /></color>"
    : "<color=green><icon='eye.png' /></color>";

private void ClickButton(int intValue)
{
    Debug.Log($"get value: {intValue}");
    if(_errorOut)
    {
        throw new Exception("Expected exception!");
    }
}

private void ToggleAndError()
{
    Toggle();
    if(_errorOut)
    {
        throw new Exception("Expected exception!");
    }
}

private void Toggle() => _errorOut = !_errorOut;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/4e02498e-ae90-4b11-8076-e26256ea0369)](https://github.com/TylerTemp/SaintsField/assets/6391063/f225115b-f7de-4273-be49-d830766e82e7)

Example of colored functions:

```csharp
[AboveButton(nameof(AsyncVoid))]
[BelowButton(nameof(AsyncWithInt))]
[PostFieldButton(nameof(AsyncUniTaskBase), "<icon=star.png/>")]
[BelowButton(nameof(AsyncUniTaskValue))]
public bool ok;

private async Task AsyncVoid()
{
    Debug.Log("Async start");
    await Task.Delay(1000);
    Debug.Log("Async end");
}

private async Task<int> AsyncWithInt()
{
    Debug.Log("Async start");
    await Task.Delay(1000);
    Debug.Log("Async end");
    return 100;
}

private async UniTask AsyncUniTaskBase()
{
    Debug.Log("Async start");
    // await UniTask.Yield();
    await UniTask.WaitUntil(() => ok);
    // throw new Exception("xx");
    Debug.Log("Async end");
}
private async UniTask<string> AsyncUniTaskValue()
{
    Debug.Log("Async start");
    // await UniTask.Yield();
    await UniTask.WaitUntil(() => ok);
    // throw new Exception("xx");
    return "fine";
}
```

[![video](https://github.com/user-attachments/assets/c6ee0aa7-2887-45f6-82dd-62e711893215)](https://github.com/user-attachments/assets/f131b677-f07c-409e-8bd6-a5237c501441)

You can control each's show/hide/enable/disable with `[Above/Below]-Button-[Show/Hide/Enable/Disable]-If`

They all shares the same syntax for show/hide/enable/disable-if

```csharp
public bool showHideToggle;

[PostFieldButtonShowIf(nameof(showHideToggle))]
[PostFieldButton(":Debug.Log", "show")]
[PostFieldButtonHideIf(nameof(showHideToggle))]
[PostFieldButton(":Debug.Log", "hide")]
public string f;

public bool disableToggle;

[PostFieldButtonDisableIf(nameof(disableToggle))]
[PostFieldButton(":Debug.Log", "disable")]
[PostFieldButtonEnableIf(nameof(disableToggle))]
[PostFieldButton(":Debug.Log", "enable")]
public string f2;
```

[![video](https://github.com/user-attachments/assets/09347e25-2b6b-4616-aa6d-18f9b53b5913)](
https://github.com/user-attachments/assets/6491805d-e5fc-4e28-9b28-2c7d1c59c2f4)

### Game Related ###

#### `Layer` ####

A dropdown selector for layer. Allowed type:

*   `string`: to pick a layer name
*   `int`: to pick a layer number. (use `1 << int` to get the mask value)
*   `LayerMask`: to pick a single layer into the `LayerMask`

*   Allow Multiple: No

Note: want a bitmask layer selector? Unity already has it. Just use `public LayerMask myLayerMask;`

```csharp
using SaintsField;

[Layer] public string layerString;
[Layer] public int layerInt;

// Unity supports multiple layer selector
public LayerMask myLayerMask;

[Layer]  // But you can enforce a single layer picker instead
public LayerMask singleLayerMask;
```

![layer](https://github.com/TylerTemp/SaintsField/assets/6391063/a7ff79a3-f7b8-48ca-8233-5facc975f5eb)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, Layer] private int layerIntRaw
{
    get => layerInt;
    set => layerInt = value;
}
```

![](https://github.com/user-attachments/assets/8f22ea70-29d9-4e3c-a823-1bf4a1880167)

It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private (int i, string s, LayerMask mask) Layer([Layer] int layerI, [Layer] string layerS, [Layer] LayerMask layerMask)
{
    return (layerI, layerS, layerMask);
}

[Button]
private (int i, string s, LayerMask mask) Layer([Layer] int layerI, [Layer] string layerS, [Layer] LayerMask layerMask)
{
    return (layerI, layerS, layerMask);
}
```

![](https://github.com/user-attachments/assets/1ade5956-9427-45fd-bbb4-0b9036bd0ea5)

#### `Scene` ####

A dropdown selector for a scene in the build list, plus "Edit Scenes In Build..." option to directly open the "Build Settings" window where you can change building scenes.

**Parameters**:

*   `bool fullPath = false`: `true` to use the full-path name, `false` to use the scene name only. Useful if you have the same scene name under different path. Only works for string field type.

*   AllowMultiple: No

```csharp
using SaintsField;

[Scene] public int _sceneInt;
[Scene] public string _sceneString;
[Scene(true)] public string _sceneFullPath;
```

![image](https://github.com/user-attachments/assets/4628d7a1-30cd-4025-b315-da5f8589f7cc)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, Scene]
private string sceneSRaw
{
    get => sceneS;
    set => sceneS = value;
}
```

![](https://github.com/user-attachments/assets/4dd7b6d3-1518-4dac-a7c8-a6715b779013)


It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private (int i, string s) ButtonParamScene([Scene] int sceneI, [Scene] string sceneS)
{
    return (sceneI, sceneS);
}

[Button]
private (int i, string s) ButtonParamScene([Scene] int sceneI, [Scene] string sceneS)
{
    return (sceneI, sceneS);
}
```

![](https://github.com/user-attachments/assets/7c6d5296-215c-416e-9179-4baa02387dd1)

#### `SortingLayer` ####


A dropdown selector for sorting layer (name or id), with an "Edit Sorting Layers..." option to directly open "Sorting Layers" tab from "Tags & Layers" inspector where you can change sorting layers.

*   Allow Multiple: No

```csharp
using SaintsField;

[SortingLayer] public string _sortingLayerString;
[SortingLayer] public int _sortingLayerInt;
```

![image](https://github.com/user-attachments/assets/a93d73c7-b7eb-4a95-9b24-7c05f96f3e38)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, SortingLayer] private string SortingLayerString
{
    get => _sortingLayerString;
    set => _sortingLayerString = value;
}
```

![](https://github.com/user-attachments/assets/8ca9f2aa-5f27-42cb-9c03-d51a94776342)

It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]  // can be used as params
private int CalcParamSortingLayerInt([SortingLayer] int sceneI)
{
    return sceneI;
}

[ShowInInspector]
[SortingLayer]  // can be used as return value
private string CalcParamSortingLayerStr([SortingLayer] string sceneS)
{
    return sceneS;
}

[Button]  // Works on Button too
private (int i, string s) ButtonParam([SortingLayer] int sceneI, [SortingLayer] string sceneS)
{
    return (sceneI, sceneS);
}
```

![](https://github.com/user-attachments/assets/a9f1cf8a-6c42-4aa2-be1a-3623ae73f5d2)

#### `Tag` ####

A dropdown selector for a tag.

*   Allow Multiple: No

```csharp
using SaintsField;

[Tag] public string tag;
```

![tag](https://github.com/user-attachments/assets/145a86b2-2abd-4bcf-9f91-9d091df1e8be)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, Tag]
private string ShowTag
{
    get => _tag;
    set => _tag = value;
}
```

![](https://github.com/user-attachments/assets/28e77b99-2c06-468b-9d63-dcac890d8fd6)

It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private string Tag([Tag] string myTag) => myTag;

[Button]
private string Tag([Tag] string myTag) => myTag;
```

![](https://github.com/user-attachments/assets/4a424fd4-c32e-40cc-8c55-7661b0eeb7c4)

#### `InputAxis` ####

A string dropdown selector for an input axis, plus an "Open Input Manager..." option to directly open "Input Manager" tab from "Project Settings" window where you can change input axes.

*   AllowMultiple: No

```csharp
using SaintsField;

[InputAxis] public string inputAxis;
```

![image](https://github.com/user-attachments/assets/21ad4a9c-9f52-44dc-b0f7-b027ed7e6025)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, InputAxis]
private string ShowInputAxis
{
    get => inputAxis;
    set => inputAxis = value;
}
```

![](https://github.com/user-attachments/assets/08365fb1-a3d7-42dc-9e37-3b7a2d5e1197)

It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private string ShowInputAxis([InputAxis] string myInput) => myInput;

[Button]
private string ShowInputAxis([InputAxis] string myInput) => myInput;
```

![](https://github.com/user-attachments/assets/e68caea9-b7dd-4103-8f33-aca67a11ef96)

#### `ShaderParam` ####

Select a shader parameter from a `shader`, `material` or `renderer`. (Requires Unity 2021.2+)

It supports string/`ShaderParam` fields and saves the shader parameter.

**Parameters**:

*   [Optional] `string name`: the target. Be a property or a callback that returns a `shader`, `material` or `renderer`.
    When omitted, it will try to get the `Renderer` component from the current component.
*   [Optional] `ShaderPropertyType propertyType`: filter the shader parameters by type. Omitted to show all types.
*   [Optional] `int index=0`: which material index to use when the target is a `Renderer`.

```csharp
[ShaderParam] public string shaderParamString;
[ShaderParam(0)] public string shaderParamAtIndex;
[ShaderParam(ShaderPropertyType.Texture)] public string shaderParamFilter;

[Separator("By Target")]
[GetComponent] public Renderer targetRenderer;

[ShaderParam(nameof(targetRenderer))] public string shaderParamRenderer;

private Material GetMat() => targetRenderer.sharedMaterial;
[ShaderParam(nameof(GetMat))] public string shaderParamMat;

private Shader GetShader() => targetRenderer.sharedMaterial.shader;
[ShaderParam(nameof(GetShader))] public string shaderParamShader;
```

![image](https://github.com/user-attachments/assets/80ba6891-2a7e-41e5-8887-74e29479f1d9)

It's recommended to use `ShaderParam` type because it can auto convert to hash id, which is much faster than using string.

```csharp
public ShaderParam shaderParamType;
// attribute is also supported
[ShaderParam(ShaderPropertyType.Float)] public ShaderParam shaderParamTypeWithFilter;

private void Awake()
{
    // directly put into `Set*()` in material, it'll convert & cache the hash id
    material.SetFloat(shaderParamTypeWithFilter, 2f);
}
```

It works with `ShowInInspector`

```csharp
[ShowInInspector, ShaderParam]
public string ShowShaderParamString
{
    get => shaderParamString;
    set => shaderParamString = value;
}
```

![](https://github.com/user-attachments/assets/0932c1dc-c647-4728-981a-cb06002d53e8)

It works with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private string ShowShaderParam([ShaderParam] string shaderS) => shaderS;

[Button]
private string ShowShaderParam([ShaderParam] string shaderS) => shaderS;
```

![](https://github.com/user-attachments/assets/6d46c784-25d7-4e69-992b-f8d920601ad0)

#### `ShaderKeyword` ####

Select a shader keyword from a `shader`, `material` or `renderer`. (Requires Unity 2021.2+)

**Parameters**:

*   [Optional] `string name`: the target. Be a property or a callback that returns a `shader`, `material` or `renderer`.
    When omitted, it will try to get the `Renderer` component from the current component.
*   [Optional] `int index=0`: which material index to use when the target is a `Renderer`.

```csharp
[ShaderKeyword] public string shaderKeywordString;
[ShaderKeyword(0)] public string shaderKeywordIndex;

[Separator("By Target")]
[GetComponent] public Renderer targetRenderer;

[ShaderKeyword(nameof(targetRenderer))] public string shaderKeywordRenderer;

private Material GetMat() => targetRenderer.sharedMaterial;
[ShaderKeyword(nameof(GetMat))] public string shaderKeywordMat;

private Shader GetShader() => targetRenderer.sharedMaterial.shader;
[ShaderKeyword(nameof(GetShader))] public string shaderKeywordShader;
```

![image](https://github.com/user-attachments/assets/aff67ea7-1dbc-4f8c-8eaa-572456b7dd07)

It works with `ShowInInspector`

```csharp
[ShowInInspector, ShaderKeyword]
private string ShowShaderKeywordString
{
    get => shaderKeywordString;
    set => shaderKeywordString = value;
}
```

![](https://github.com/user-attachments/assets/a087d6a5-014e-4ed1-9ede-209199eabdbd)

It works with `ShowInInspector`/`Button` parameters & return value

```csharp
[ShowInInspector]
[ShaderParam]
private string ShowShaderParam([ShaderParam] string shaderS) => shaderS;

[Button]
[ShaderParam]
private string ShowShaderParam([ShaderParam] string shaderS) => shaderS;
```

![](https://github.com/user-attachments/assets/a1a41a57-d605-43dd-b836-30e0dc01e3dd)

### Toggle & Switch ###

#### `GameObjectActive` ####

A toggle button to toggle the `GameObject.activeSelf` of the field.

This does not require the field to be `GameObject`. It can be a component which already attached to a `GameObject`.

*   AllowMultiple: No

```csharp
using SaintsField;

[GameObjectActive] public GameObject _go;
[GameObjectActive] public GameObjectActiveExample _component;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/19944339-4bfa-4b10-b1fb-b50e0b0433e0)](https://github.com/TylerTemp/SaintsField/assets/6391063/ddb0bd02-8869-47b9-aac4-880ab9bfb81a)

#### `SpriteToggle` ####

A toggle button to toggle the `Sprite` of the target.

The field itself must be `Sprite`.

*   `string imageOrSpriteRenderer`

    the target, must be either `UI.Image` or `SpriteRenderer`

*   AllowMultiple: Yes

```csharp
using SaintsField;

[field: SerializeField] private Image _image;
[field: SerializeField] private SpriteRenderer _sprite;

[SerializeField
 , SpriteToggle(nameof(_image))
 , SpriteToggle(nameof(_sprite))
] private Sprite _sprite1;
[SerializeField
 , SpriteToggle(nameof(_image))
 , SpriteToggle(nameof(_sprite))
] private Sprite _sprite2;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/70ae0697-d13b-460d-be8b-30d4f823659b)](https://github.com/TylerTemp/SaintsField/assets/6391063/705498e9-4d70-482f-9ae6-b231cd9497ca)

#### `MaterialToggle` ####

A toggle button to toggle the `Material` of the target.

The field itself must be `Material`.

*   `string rendererName=null`

    the target, must be `Renderer` (or its subClass like `MeshRenderer`). When using null, it will try to get the `Renderer` component from the current component

*   `int index=0`

    which slot index of `materials` on `Renderer` you want to swap

*   AllowMultiple: Yes

```csharp
using SaintsField;

public Renderer targetRenderer;
[MaterialToggle(nameof(targetRenderer))] public Material _mat1;
[MaterialToggle(nameof(targetRenderer))] public Material _mat2;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/cd949e21-e07e-4ee7-8239-280d5d7b8ce1)](https://github.com/TylerTemp/SaintsField/assets/6391063/00c5702c-a41e-42a4-abb1-97a0713c3f66)

#### `ColorToggle` ####

A toggle button to toggle color for `Image`, `Button`, `SpriteRenderer` or `Renderer`

The field itself must be `Color`.

*   `string compName=null`

    the target, must be `Image`, `Button`, `SpriteRenderer`, or `Renderer` (or its subClass like `MeshRenderer`).

    When using `null`, it will try to get the correct component from the target object of this field by order.

    When it's a `Renderer`, it will change the material's `.color` property.

    When it's a `Button`, it will change the button's `targetGraphic.color` property.

*   `int index=0`

    (only works for `Renderer` type) which slot index of `materials` on `Renderer` you want to apply the color

*   AllowMultiple: Yes

```csharp
using SaintsField;

// auto find on the target object
[SerializeField, ColorToggle] private Color _onColor;
[SerializeField, ColorToggle] private Color _offColor;

[Space]
// by name
[SerializeField] private Image _image;
[SerializeField, ColorToggle(nameof(_image))] private Color _onColor2;
[SerializeField, ColorToggle(nameof(_image))] private Color _offColor2;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/ce592999-0912-4c94-85dd-a8e428b1c321)](https://github.com/TylerTemp/SaintsField/assets/6391063/236eea74-a902-4f40-b0b9-ab3f2b7c1dbe)




### Data Editor ###

#### `Expandable` ####

Make serializable object expandable. (E.g. `ScriptableObject`, `MonoBehavior`)

Known issues:
1.  the `Foldout` will NOT be placed at the left space like a Unity's default foldout component, because Unity limited the `PropertyDrawer` to be drawn inside the rect Unity gives. Trying outside the rect will make the target non-interactable.
    But in early Unity (like 2019.1), Unity will force `Foldout` to be out of rect on top leve, but not on array/list level... so you may see different outcomes on different Unity version.

    If you see unexpected space or overlap between foldout and label, use `Tools` - `Saints Field` - `Create or Edit SaintsField Config` to change the config.

2.  `ReadOnly` (and `DisableIf`, `EnableIf`) can NOT disable the expanded fields. This is because `InspectorElement` does not work with `SetEnable(false)`, neither with `pickingMode=Ignore`. This can not be fixed unless Unity fixes it.

*   Allow Multiple: No

```csharp
using SaintsField;

[Expandable] public ScriptableObject _scriptable;
```

![expandable](https://github.com/TylerTemp/SaintsField/assets/6391063/92fd1f45-82c5-4d5e-bbc4-c9a70fefe158)

#### `ReferencePicker` ####

A dropdown to pick a referenced value for Unity's [`SerializeReference`](https://docs.unity3d.com/ScriptReference/SerializeReference.html).

You can use this to pick non UnityObject object like `interface` or polymorphism `class`. If the target has custom drawer, the drawer will be used.

Limitation:
1.  The target must have a public constructor with no required arguments.
2.  It'll try to copy field values when changing types but not guaranteed. `struct` will not get copied value (it's too tricky to deal a struct)

Parameters:

*   `bool hideLabel=false`: true to hide the label of picked type

Allow Multiple: No

```csharp
using SaintsField;

[Serializable]
public class Base1Fruit
{
    public GameObject base1;
}

[Serializable]
public class Base2Fruit: Base1Fruit
{
    public int base2;
}

[Serializable]
public class Apple : Base2Fruit
{
    public string apple;
    public GameObject applePrefab;
}

[Serializable]
public class Orange : Base2Fruit
{
    public bool orange;
}

[SerializeReference, ReferencePicker]
public Base2Fruit item;

public interface IRefInterface
{
    public int TheInt { get; }
}

// works for struct
[Serializable]
public struct StructImpl : IRefInterface
{
    [field: SerializeField]
    public int TheInt { get; set; }
    public string myStruct;
}

[Serializable]
public class ClassDirect: IRefInterface
{
    [field: SerializeField, Range(0, 10)]
    public int TheInt { get; set; }
}

// abstract type will be skipped
public abstract class ClassSubAbs : ClassDirect
{
    public abstract string AbsValue { get; }
}

[Serializable]
public class ClassSub1 : ClassSubAbs
{
    public string sub1;
    public override string AbsValue => $"Sub1: {sub1}";
}

[Serializable]
public class ClassSub2 : ClassSubAbs
{
    public string sub2;
    public override string AbsValue => $"Sub2: {sub2}";
}

[SerializeReference, ReferencePicker]
public IRefInterface myInterface;
```

![reference_picker](https://github.com/TylerTemp/SaintsField/assets/6391063/06b1a8f6-806e-49c3-b491-a810bc885595)

If you have custom drawer of that type, the drawer will be used:

[![video](https://github.com/user-attachments/assets/7befcee8-aaeb-44f9-b2c9-59c74e2f2e5b)](https://github.com/user-attachments/assets/358b187d-030a-4162-8bcc-9c1c9fe47de2)

#### `SaintsRow` ####

`SaintsRow` attribute allows you to draw `Button`, `Layout`, `ShowInInspector`, `DOTweenPlay` etc. (all `SaintsEditor` specific attributes) in a `Serializable` object (usually a class or a struct).

> [!TIP]
> If you've enabled `SaintsEditor`, you do not need this attribute at all. It'll kickin by default.

Parameters:

*   `bool inline=false`

    If true, it'll draw the `Serializable` inline like it's directly in the `MonoBehavior`

*   Allow Multiple: No

Special Note:

After applying this attribute, only pure `PropertyDrawer`, and decorators from `SaintsEditor` works on this target. Which means, using third party's `PropertyDrawer` is fine, but decorator of Editor level (e.g. Odin's `Button`, NaughtyAttributes' `Button`) will not work.

```csharp
using SaintsField;
using SaintsField.Playa;  // SaintsEditor is not required here

[Serializable]
public struct Nest
{
    public string nest2Str;  // normal field
    [Button]  // function button
    private void Nest2Btn() => Debug.Log("Call Nest2Btn");
    // static field (non serializable)
    [ShowInInspector] public static Color StaticColor => Color.cyan;
    // const field (non serializable)
    [ShowInInspector] public const float Pi = 3.14f;
    // normal attribute drawer works as expected
    [BelowImage(maxWidth: 25)] public SpriteRenderer spriteRenderer;

    [DOTweenPlay]  // DOTween helper
    private Sequence PlayColor()
    {
        return DOTween.Sequence()
            .Append(spriteRenderer.DOColor(Color.red, 1f))
            .Append(spriteRenderer.DOColor(Color.green, 1f))
            .Append(spriteRenderer.DOColor(Color.blue, 1f))
            .SetLoops(-1);
    }
    [DOTweenPlay("Position")]
    private Sequence PlayTween2()
    {
        return DOTween.Sequence()
                .Append(spriteRenderer.transform.DOMove(Vector3.up, 1f))
                .Append(spriteRenderer.transform.DOMove(Vector3.right, 1f))
                .Append(spriteRenderer.transform.DOMove(Vector3.down, 1f))
                .Append(spriteRenderer.transform.DOMove(Vector3.left, 1f))
                .Append(spriteRenderer.transform.DOMove(Vector3.zero, 1f))
            ;
    }
}

[SaintsRow]
public Nest n1;
```

![saints_row](https://github.com/TylerTemp/SaintsField/assets/6391063/d8465de6-0741-4bfb-aa0d-3042422ca56c)

To show a `Serializable` inline like it's directly in the `MonoBehavior`:

```csharp
using SaintsField;

[Serializable]
public struct MyStruct
{
    public int structInt;
    public bool structBool;
}

[SaintsRow(inline: true)]
public MyStruct myStructInline;

public string normalStringField;
```

![saints_row_inline](https://github.com/TylerTemp/SaintsField/assets/6391063/571f4a05-91e0-4860-9ea2-bff6b1fe1d58)

**SerializeReference**

`SaintsRow` can work on `SerializeReference`. If using it together with `ReferencePicker`, ensure `ReferencePicker` is before `SaintsRow`!

```csharp
using SaintsField;

public interface IRefInterface
{
    public int TheInt { get; }
}

[Serializable]
public struct StructImpl : IRefInterface
{
    [field: SerializeField]
    public int TheInt { get; set; }
    [LayoutStart("Hi", ELayout.FoldoutBox)]
    public string myStruct;

    public ClassDirect nestedClass;
}

[SerializeReference, ReferencePicker, SaintsRow]
public IRefInterface saints;

[SerializeReference, ReferencePicker(hideLabel: true), SaintsRow(inline: true)]
public IRefInterface inline;
```

![image](https://github.com/user-attachments/assets/a3735317-68bf-4a43-a97f-5d19c2d0c96c)

**Drawer**

alternatively, you can make a drawer for your data type to omit `[SaintsRow]` everywhere:

```csharp
using SaintsField.Editor.Playa;

[CustomPropertyDrawer(typeof(Nest))]
public class MySaintsRowAttributeDrawer: SaintsRowAttributeDrawer {}
```

#### `ListDrawerSettings` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Allow you to search and paging a large list/array.

Parameters:

*   `bool searchable = false`: allow search in the list/array
*   `int numberOfItemsPerPage = 0`: how many items per page by default. `<=0` means no paging
*   `string extraSearch = null`: set a callback function to use your custom search. If not match, use the default search.

Note about input:

*   When input anything, it'll wait for 0.6 seconds for next input, then perform the actual searching
*   You can always use `Enter` to search immediately

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[Serializable]
public struct MyData
{
    public int myInt;
    public string myString;
    public GameObject myGameObject;
    public string[] myStrings;
}

[ListDrawerSettings(searchable: true, numberOfItemsPerPage: 3)]
public MyData[] myDataArr;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/08c6da9a-e613-4e94-8933-3d7a92f7cb33)

The first input is where you can search. The next input can adjust how many items per page. The last part is the paging.

**Async Search**

In UI Toolkit you can also see the async searching which does not block the editor when searching in a BIG list:

[![video](https://github.com/user-attachments/assets/f76a68c5-fc27-4ecd-ab4b-eebec37f882d)](https://github.com/user-attachments/assets/3b4a1fd7-c5fb-4ed5-98ed-66645abb5512)

**Custom Search**

`extraSearch` uses the following signiture:

*   `bool CustomSearch(T item, int index, IReadOnlyList<SaintsField.Playa.ListSearchToken> searchToken)`
*   `bool CustomSearch(T item, IReadOnlyList<SaintsField.Playa.ListSearchToken> searchToken)`
*   `bool CustomSearch(int index, IReadOnlyList<SaintsField.Playa.ListSearchToken> searchToken)`

`ListSearchToken` is a struct of:

```csharp
public readonly struct ListSearchToken
{
    public readonly ListSearchType Type;  // filter type: Include, Exclude
    public readonly string Token;  // search string
}
```

example:

```csharp
[Serializable]
public enum WeaponType
{
    Sword,
    Arch,
    Hammer,
}

[Serializable]
public struct Weapon
{
    public WeaponType weaponType;
    public string description;
}

private bool ExtraSearch(Weapon weapon, int _, IReadOnlyList<ListSearchToken> tokens)
{
    string searchName = new Dictionary<WeaponType, string>
    {
        { WeaponType.Arch , "弓箭 双手" },
        { WeaponType.Sword , "刀剑 单手" },
        { WeaponType.Hammer, "大锤 双手" },
    }[weapon.weaponType];
    return RuntimeUtil.SimpleSearch(searchName, tokens);
}

[ListDrawerSettings(extraSearch: nameof(ExtraSearch))]
public Weapon[] weapons;
```

You can now search as you want, both your custom search & serialized property search:

[![video](https://github.com/user-attachments/assets/a32b3592-68f6-4207-8142-3d895c926de1)](https://github.com/user-attachments/assets/d7fd4e08-355f-460b-88fb-2e874f58cb01)

**ShowInInspector** is supported with this attribute.

```csharp
[ShowInInspector, ListDrawerSettings(numberOfItemsPerPage: 5)]
private List<MyStruct> FullFeatures = new List<MyStruct>{ /*...*/ };
```

![](https://github.com/user-attachments/assets/c5a24f62-60f5-4fd4-8603-f7db9d985907)

#### `Chips` ####

> [!IMPORTANT]
> Enable `SaintsEditor` and use a UI Toolkit inspector before using

*   Display an array/list as a row of removable chips. 
*   Support search for a value. 
*   Drag an chip to reorder it.
*   Support asynchronous requests
*   Support search as you type

Similar to `Dropdown`: string callback that returns a `Dropdown<T>` or an enumerable (support async call of `Task`, `UniTask`, or `IEnumerator`), omit the callback for an enum or a type with static values.

**Arguments**

*   `string callback=null`: callback used to obtain the available values.
*   `EUnique unique=EUnique.None`: When using on a list/array, a duplicated option can be removed if `Enique.Remove`, or disabled if `EUnique.Disable`. No use for non-list/array.
*   `bool slashAsSub = true`: should it tread `/` as path seperator in dropdown? This is helpful if you have SaintsField enabled, and has `enum` defined with `InspectorName`, but the `/` does not mean for grouping

```csharp
using SaintsField;

[Serializable]
public enum Equipment
{
    Special,
    
    [InspectorName("Weapon/Sword")]
    Sword,

    [InspectorName("Weapon/Bow")]
    Bow,

    [InspectorName("Armor/Shield")]
    Shield,
}

[Chips] public Equipment[] normalList;
// duplicated options are disabled
[Chips(EUnique.Disable)] public Equipment[] disableList;
// duplicated options are removed
[Chips(EUnique.Remove)] public Equipment[] removeList;

[Chips(nameof(GetTags), slashAsSub = false)]  // callback
public List<string> tags;

private IEnumerable<string> GetTags() => new[]
{
    "Player",
    "Enemy/Boss",
    "Environment",
};

[Chips(nameof(GetEnvAsync))]  // async
public List<int> envLayer;

private IEnumerator GetEnvAsync()  // you can also use Waitable<Dropdown<int>>/Task<Dropdown<int>>
{
    yield return new WaitForSeconds(2);

    yield return new Dropdown<int>()
    {
        { "Basic", 1 },
        { "Advanced/MiniBoss", 2 },
        { "Advanced/Boss", 2 },
        { "Final/Boss", 3 },
    };
}
```

[![video](https://github.com/user-attachments/assets/28ba62b9-c996-4bc3-a866-bd9b1b2e4cb4)](https://github.com/user-attachments/assets/35ae998f-548b-4ba4-b495-bc358ef18779)

You can set icon and color if using `Dropdown<T>`

```csharp
using SaintsField;

[Chips(nameof(GetIcons))]
public List<int> withIcons;

private Dropdown<int> GetIcons()
{
    return new Dropdown<int>
    {
        { "Search", 1, false, "search.png", Color.brown },
        { "Play", 2, true, "play.png" },  // disable
        { "Star", 3, false, "star.png", EColor.Gold.GetColor() },
        { "Pencil", 4, false, "pencil.png" },
    };
}
```

![](https://github.com/user-attachments/assets/cab9e2c1-0566-4af3-8c8c-e648f4949b53)

You can combine `[AboveText]` and `[LabelText(null)]` to make a full-line input, which will looks much like a standard chip picker

```csharp
using SaintsField;

[AboveText("<label/>")]
[LabelText(null)]
[Chips(nameof(GetLongList))]
public List<string> longList;
```

![](https://github.com/user-attachments/assets/d4a92a2e-3c63-463f-9e2a-d0ed38771b16)

You can drag to re-order just like Unity's default list.
Use left-right arrow in input to change where you want to insert a new item.
Use `backspace` to delete the front item.
Use up-down arrow to select, and `enter` to pick the item from the popup.

[![video](https://github.com/user-attachments/assets/445aca48-b3bb-419f-aa09-339ac0ebbd90)](https://github.com/user-attachments/assets/69b8e22e-6e8c-41cc-bc50-7be0a88e8f83)

To make a "search as you type", pass callback with parameters:

```csharp
private IEnumerable<T> Callback(string search);
private Dropdown<T> Callback(string search);
private T[] Callback(string search);
private List<T> Callback(string search);
```

If your options are asynchronous (need load from resource/internet etc), use `Task`/`UniTask`/`Awaitable`/`IEnumerator` of `Dropdown<T> value

```csharp
private async Task<Dropdown<T>> Callback(string search);
private async UniTask<Dropdown<T>> Callback(string search);
private async Awaitable<Dropdown<T>> Callback(string search);
private async IEnumerator<Dropdown<T>> Callback(string search);
```

Example:

```csharp
using SaintsField;

[Serializable]
public struct TopFilm
{
    public string title;
    public int year;

    // Other implemented like IEquatable<TopFilm>
}

// Search as you type
[Chips(nameof(PickFilmWhileTyping))] public TopFilm[] pickFilmWhileTyping;

private IEnumerable<TopFilm> PickFilmWhileTyping(string search)
{
    string searchLow = search.Trim().ToLower();
    foreach (TopFilm topFilm in TopFilms)
    {
        if (topFilm.title.ToLower().Contains(searchLow))
        {
            yield return topFilm;
        }
    }
}

// If your resource need prepare, you can also wait
[Chips(nameof(PickFilmWhileTypingWait))] public TopFilm[] pickFilmWhileTypingWait;

private async Task<Dropdown<TopFilm>> PickFilmWhileTypingWait(string search)
{
    await Task.Delay(2000);  // prepare your resource and wait for the result

    Dropdown<TopFilm> result = new Dropdown<TopFilm>();
    foreach (TopFilm each in PickFilmWhileTyping(search))
    {
        result.Add(each.ToString(), each);
    }

    return result;
}
```

[![video](https://github.com/user-attachments/assets/17f1c4a8-5557-4ccb-843c-5f63b9819757)](https://github.com/user-attachments/assets/bc0b6383-7c6f-4634-9503-bfb87dfdd9ce)

#### `Table` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Show a list/array of class/struct/`ScriptableObject`(or `MonoBehavior` if you like) as a table.

It allows to resize the rows, hide rows.

UI Toolkit: `Button`, `ShowInInspector` & `Playa*` will work as expected, and `Layout` will be ignored.

**Parameters**:

*   `bool hideAddButton=false`: Should the add button be hidden?
*   `bool hideRemoveButton=false`: Shoule the remove button be hidden?
*   `bool defaultCollapse=false`: Should all the rows be collapsed by default?
*   `bool searchable=false`: allow to search the whole table and each columns
*   `int numberOfItemsPerPage=0`: allow paging
*   `string extraSearch=null`: a callback to set extra searching
*   `bool searchableAll=false`: allow to search the whole table
*   `bool searchableCols=true`: allow to search each columns

extraSearch callback signatures:

```csharp
bool ExtraSearch(T item, IReadOnlyList<ListSearchToken> tokens);
bool ExtraSearch(int index, IReadOnlyList<ListSearchToken> tokens);
bool ExtraSearch(T item, int index, IReadOnlyList<ListSearchToken> tokens);
```

Example:

```csharp
using SaintsField;

[Table]
public Scriptable[] scriptableArray;

[Serializable]
public struct MyStruct
{
    public int myInt;
    public string myString;
    public GameObject myObject;
}

[Table]
public MyStruct[] myStructs;
```

[![video](https://github.com/user-attachments/assets/82193a57-c051-4188-950d-9e7a9ee6e08d)](https://github.com/user-attachments/assets/1c574c0c-56e0-4912-8e00-49fb7e29d80c)

You can use foldout on beginning of each row to fold/expand the row. Or use menu on top right to toggle all

[![video](https://github.com/user-attachments/assets/87169f32-ba3b-4506-8af6-362a67c61ebe)](https://github.com/user-attachments/assets/95c52aad-83d0-492c-9364-5001f3ebfbba)

**`TableColumn`**

`TableColumn` allows you to merge multiple fields into one column.

```csharp
[Serializable]
public struct MyStruct
{
    public int myInt;

    [TableColumn("Value"), AboveText]
    public string myString;
    [TableColumn("Value"), AboveText]
    public GameObject myObject;
}

[Table]
public List<MyStruct> myStructs;
```

![image](https://github.com/user-attachments/assets/53a20670-c281-49e1-a034-c11d96d270bc)

You can also use `Button`, `ShowInInspector` etc.:

```csharp
using SaintsField;
using SaintsField.Playa;

[Serializable]
public struct MyValueStruct
{
    // ...

    [TableColumn("Buttons")]
    [Button("Ok")]
    public void BtnOk() {}

    [TableColumn("Buttons")]
    [Button("Cancel")]
    public void BtnCancel() {}

    [ShowInInspector] private int _showI;
}

[Table, DefaultExpand]
public MyValueStruct[] myStructs;
```

![image](https://github.com/user-attachments/assets/01190ea1-97b7-4654-84ea-1ca4388739a9)

**`TableHide`**

You can use `TableHide` attribute to exclude some column from the table. It'll hide the column by default, and you can still toggle it in header - right click menu

```csharp
[Serializable]
public struct MyStruct
{
    // Hide a single row
    [TableHide] public int hideMeInTable;

    // Hide a grouped column
    [TableColumn("HideGroup"), TableHide]
    public int hideMeGroup1;

    [TableColumn("HideGroup")]
    [ShowInInspector] private const int HideMeGroup2 = 2;

}

[Table]
public List<MyStruct> myStructs;
```

[![video](https://github.com/user-attachments/assets/2bf6480a-65f7-4dfc-bf96-bfee9497428e)](https://github.com/user-attachments/assets/66fa7d10-427c-4f8c-b23f-f4bb29faa9f6)

**`TableHeaders`/`TableHeadersHide`**

You can use `TableHeaders` to default show some columns for the table, or `TableHeadersHide` to hide them.

Note: this does not remove the header, but hide it by default. You can still toggle it in header - right click menu.

Thus, it'll only affect the appearance when the table is rendered, and will NOT dynamicly update it, unless you select away and back, as it will trigger the re-paint process.

**Parameters**:

*   `string headers...`: the headers to show/hide.

    If it starts with `$`, a callback/property/field value is used. The target must return a string, or `IEnumerable<string>`

```csharp
using SaintsField;

[Serializable]
public struct TableHeaderStruct
{
    public int i1;

    [TableColumn("Custom Header")] public int i2;
    [TableColumn("Custom Header")] [Button] private void D() {}

    public string str1;
    public string str2;

    [TableColumn("String")] public string str3;
    [TableColumn("String")] public string str4;

    public string str5;
    public string str6;
}

[Table]
[TableHeaders(  // what should be shown by default
    nameof(TableHeaderStruct.i1),  // directly name
    "Custom Header",  // directly custom name
    "$" + nameof(showTableHeader),  // callback of a single name
    "$" + nameof(ShowTableHeaders))  // callback of mutiple names
]
public TableHeaderStruct[] tableStruct;

[Table]
[TableHeadersHide(  // what should be hidden by default
        nameof(TableHeaderStruct.i1),  // directly name
        "Custom Header",  // directly custom name
        "$" + nameof(showTableHeader),  // callback of a single name
        "$" + nameof(ShowTableHeaders))  // callback of mutiple names
]
public TableHeaderStruct[] tableHideStruct;

[Space]
public string showTableHeader = nameof(TableHeaderStruct.str2);

protected virtual IEnumerable<string> ShowTableHeaders() => new[]
{
    nameof(TableHeaderStruct.str5),
    nameof(TableHeaderStruct.str6),
};
```

Then you can inherent or change field to make the table display differently

```csharp
public class TableHeadersExampleInh : TableHeadersExample
{
    protected override IEnumerable<string> ShowTableHeaders() => new[]
    {
        "String",
    };
}
```

Results:

![image](https://github.com/user-attachments/assets/c33a6875-bebd-4998-bfec-97575ac781ec)

You can set paging or manually toggle it in config button

```csharp
[Table(numberOfItemsPerPage: 5)] public MyStruct[] numbers;
```

![](https://github.com/user-attachments/assets/8c6b5121-d9fd-4c94-9a25-5508fea91d5a)

`Table` works with `ShowInInspector` and `Button`

```csharp
[ShowInInspector, Table(numberOfItemsPerPage: 3)]
private MyStruct[] ShowNumbers;

[Button, Table]  // display returned value as table
private MyStruct[] LogNumbers([Table(searchable: true, numberOfItemsPerPage: 3)] MyStruct[] rows)  // use table to fill the param
{
    Debug.Log(rows == null ? "No rows" : $"Rows: {rows.Length}");
    return rows;
}
```

#### `ShowInInspector` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Show a non-serialized target, be a field, property or a method.

This attribute allow you to edit the corresponding field like odin do. It does not use custom drawer even the type has one (Same as Odin)

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

// const
[ShowInInspector] public const float MyConstFloat = 3.14f;
// static
[ShowInInspector] public static readonly Color MyColor = Color.green;

// auto-property
[ShowInInspector]
public Color AutoColor
{
    get => Color.green;
    set {}
}
```

![show_in_inspector](https://github.com/TylerTemp/SaintsField/assets/6391063/3e6158b4-6950-42b1-b102-3c8884a59899)

You can use it on a function to show a computed value. If parameters / return value is provided, they'll be shown too.

```csharp
using SaintsField.Playa;
// A function is also supported
[ShowInInspector]
private string Function() => $"Function is supported ({Random.Range(0, 10)})";

// Make a function like a real time calculator
[ShowInInspector]
private int AddCalculator(int a, int b)
{
    return a + b;
}

// class, struct and unity object are supported too
private class ClassType
{
    public Transform Value;
}
[ShowInInspector]
private ClassType GetClassType(int index) => new ClassType { Value = childrenTrans[index % childrenTrans.Length] };
```
[![video](https://github.com/user-attachments/assets/2331745f-f950-4b84-a06a-75264b2d2f24)](https://github.com/user-attachments/assets/9b6a8be1-acc3-4322-b6e5-76b596e736e3)


A null-class can be created, edited and set to `null`:

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

private class MyClass
{
    public string MyString;
}

[ShowInInspector] private MyClass _myClass;
[ShowInInspector] private MyClass _myClassD = new MyClass
{
    MyString = "Hi",
};
```

[![video](https://github.com/user-attachments/assets/b1c69072-76af-46ac-9c20-c3e8f6671e84)](https://github.com/user-attachments/assets/8928b38c-d756-4ff5-b924-e4b5a0f3543e)

An array/list can be created, edited and set to `null`:

```csharp
using SaintsField;

private class MyClass
{
    public string MyString;
    public GameObject MyObj;
    private MyEnum _myEnum;
}

[ShowInInspector] private Color[] _colors = {Color.red, Color.green, Color.blue};
[ShowInInspector, Ordered] private Color[] _colorEmptyArray;

[Button, Ordered]
private void ArrayChange0ToRed()
{
    _colorEmptyArray[0] = Color.red;
}

[ShowInInspector, Ordered] private MyClass[] _myClasses;
```

[![video](https://github.com/user-attachments/assets/99201b88-439c-4508-a1cf-04cf32748ca7)](https://github.com/user-attachments/assets/0baed2e8-13ad-41f8-88e4-9a8bb32d0dd1)

It can also create/edit an interface. Depending on the actual type is Unity Object or general class/struct, it'll show object picker or field editor accordingly.

```csharp
public class GeneralDummyClass: IDummy
{
    public string GetComment()
    {
        return "DummyClass";
    }

    public int MyInt { get; set; }
    public int GenDumInt;
    public string GenDumString;
}

[ShowInInspector] private static IDummy _dummy;

[Button]
private void DebugDummy() => Debug.Log(_dummy);
```

[![video](https://github.com/user-attachments/assets/ea978ef2-6c6f-492d-8c2d-1befffe014d9)](https://github.com/user-attachments/assets/ca9bc4e5-abb3-4635-b41b-96101d63d264)

dictionary/`IReadOnlyDictionary` is now supported

```csharp
[ShowInInspector] private Dictionary<string, int> _myDictionaryNull;

[Button]
private void DictExternalAdd()
{
    _myDictionaryNull["External"] = 1;
}
```

[![video](https://github.com/user-attachments/assets/dd3e7add-36f3-4f59-918c-58022d68cac6)](https://github.com/user-attachments/assets/57baefa0-144c-4c7f-8100-dd7b102d3935)

**`UnityEvent` Support**

Using on a `UnityEvent` (or a `UnityEvent<...>`) allows you to inspect callbacks added in runtime. (Note: Serialized callback will not show)

This is useful if you want to see what is registered to this event.

```csharp
using SaintsField.Playa;

[ShowInInspector]
public UnityEvent _event;  // directly using on a serialized UnityEvent is supported

[ShowInInspector] private UnityEvent showEvent => _event;  // non-serialized type is also fine
```

[![video](https://github.com/user-attachments/assets/28ad0038-e028-442f-9859-25a0c4b3da3d)](https://github.com/user-attachments/assets/b9a1134b-cad7-4a66-947b-426194238f8d)

If it requires arguments, you can manually input it before invoke:

```csharp
[ShowInInspector]
public UnityEvent<int, GameObject> _eventWithParameters;  // you can manually set int, GameObject before invoke in Inspector=
```

[![video](https://github.com/user-attachments/assets/25847b51-0659-4ff0-8e52-01910a52a80a)](https://github.com/user-attachments/assets/c07083c2-4879-4b58-a363-bfe8d655c652)

**Supported Attributes**: `ShowInInspector` can work together with many attributes, please see each attribute section to know if it's been supported.

### Numerical ###

#### `Rate` ####

A rating stars tool for an `int` field.

Parameters:

*   `int min` minimum value of the rating. Must be equal to or greater than 0.

    When it's equal to 0, it'll draw a red slashed star to select `0`.

    When it's greater than 0, it will draw `min` number of fixed stars that you can not un-rate.

*   `int max` maximum value of the rating. Must be greater than `min`.

*   Allow Multiple: No

```csharp
using SaintsField;

[Rate(0, 5)] public int rate0To5;
[Rate(1, 5)] public int rate1To5;
[Rate(3, 5)] public int rate3To5;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/c3a0509e-b211-4a62-92c8-7bc8c3866cf4)](https://github.com/TylerTemp/SaintsField/assets/6391063/a506681f-92f8-42ab-b08d-483b26b2f7c3)

It works with `ShowInInspector`:

```csharp
[ShowInInspector, Rate(0, 5)]
public int ShowRate0To5
{
    get => rate0To5;
    set => rate0To5 = value;
}
```

![](https://github.com/user-attachments/assets/f0f35c9b-12cd-41a6-b8a8-7bf5b0502270)

It works with `ShowInInspector`/`Button` parameters and return value:

```csharp
[ShowInInspector]
[Rate(1, 5)]
private int ShowRate([Rate(0, 5)] int rate) => rate;

[Button]
[Rate(1, 5)]
private int ShowRate([Rate(0, 5)] int rate) => rate;
```

![](https://github.com/user-attachments/assets/69762ee9-fcca-44f4-8e69-802fd7b4ebc7)

#### `Unit` ####

`Unit` allows you to input numeric fields in different unit than the serialized type.

Use the unit button at the end of the field to select any registered unit in the same category.

Parameters:

*   `EUnit|string baseUnit`: The unit you want to serialized as
*   [Optional] `EUnit|string displayUnit`: The default displaying unit.

Allow Multiple: No

```csharp
using SaintsField;

// saved as meter
[Unit(EUnit.Meter)] public float distanceInMeters;
// saved as degree, default displayed as radian
[Unit(EUnit.Degree, EUnit.Radian)] public float angle;
```

[![video](https://github.com/user-attachments/assets/55209b94-1a7d-4ae6-8d02-31038ee989c3)](https://github.com/user-attachments/assets/407cc6eb-82bd-4919-aded-76e94433cb4d)

See the [EUnit.cs](https://github.com/TylerTemp/SaintsField/blob/master/Runtime/EUnit.cs) to know all the supported built-in types.

Custom units are supported (NOTE: THIS IS EDITOR SCRIPT!) from an Editor script.

For example, one meter is two game tiles:

```csharp
using SaintsField;
#if UNITY_EDITOR
using SaintsField.Editor.Units;
using UnityEditor;
#endif

[InfoBox("Game Tile is registered below in this file. The value remains serialized in meters.")]
[Unit(EUnit.Meter, "Game Tile")]
public float customDistanceInMeters = 1f;

#if UNITY_EDITOR && SAINTSFIELD_DEBUG
[InitializeOnLoadMethod]
public static void Register()
{
    if (!UnitRegistry.GetUnitInfo("Game Tile").found)
    {
        UnitRegistry.AddCustomUnit(
            "Game Tile",  // name
            new[] { "tile" },  // symbols
            EUnitCategory.Distance,  // category, see https://github.com/TylerTemp/SaintsField/blob/master/Runtime/EUnitCategory.cs
            2m  // multiplier: how the base unit convert to this
        );
    }
}
#endif
```

![](https://github.com/user-attachments/assets/acf2ff22-de8f-4c43-a55a-887db7068d8c)

#### `PropRange` ####

Very like Unity's `Range` but allow you to dynamically change the range, plus allow to set range step.

Supports int, uint, short, ushort, byte, sbyte, long, ulong, float, double

For each argument:

*   `string minCallback` or `float min`: the minimum value of the slider, or a property/callback name.
*   `string maxCallback` or `float max`: the maximum value of the slider, or a property/callback name.
*   `float step=-1f`: the step for the range. `<= 0` means no limit.

```csharp
using SaintsField;

public int min;
public int max;

[PropRange(nameof(min), nameof(max))] public float rangeFloat;
[PropRange(nameof(min), nameof(max))] public int rangeInt;

[PropRange(nameof(min), nameof(max), step: 0.5f)] public float rangeFloatStep;
[PropRange(nameof(min), nameof(max), step: 2)] public int rangeIntStep;
```

![range](https://github.com/TylerTemp/SaintsField/assets/6391063/55f3fc5a-3ee4-4bd8-9b0a-cd016a7a79e7)

**Unit**

`Unit` Changes the unit of how `PropRange` displays. For example,
`[Unit(EUnit.Ratio, EUnit.Percent)]` displays percent while serializing the actual ratio.

```csharp
[
    PropRange(0f, 1f, step: 0.05f),
    Unit(EUnit.Ratio, EUnit.Percent),
    BelowText("$" + nameof(DisplayActualValue)),
] public float stepRange;

private string DisplayActualValue(float av) => $"<color=gray>Actual Value: {av}";
```

[![video](https://github.com/user-attachments/assets/e035cbfe-8564-4b0b-8696-efbfcb59d822)](https://github.com/user-attachments/assets/2e21a340-3a38-4207-82cb-11d648161487)

`PropRange` can work with `ShowInInspector`

```csharp
[ShowInInspector, PropRange(nameof(min), nameof(max))]
public int RawPropRange
{
    get => propRange;
    set => propRange = value;
}
```

![](https://github.com/user-attachments/assets/06c450ee-9fb4-457c-b0aa-4aeb26a8de35)

`PropRange` can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private int ShowPropR([PropRange(0, 100)] int p) => p;

[ShowInInspector]
private int ShowPropR([PropRange(0, 100)] int p) => p;
```

![](https://github.com/user-attachments/assets/8227f4f1-9342-4068-b37d-c755eb70e8e8)

#### `MinMaxSlider` ####

A range slider for `Vector2` or `Vector2Int`

For each argument:

*   `int|float min` or `string minCallback`: the minimum value of the slider, or a property/callback name.
*   `int|float max` or `string maxCallback`: the maximum value of the slider, or a property/callback name.
*   `int|float step=1|-1f`: the step of the slider, `<= 0` means no limit. By default, int type use `1` and float type use `-1f`

*   Allow Multiple: No

a full-featured example:

```csharp
using SaintsField;

[MinMaxSlider(-1f, 3f, 0.3f)]
public Vector2 vector2Step03;

[MinMaxSlider(0, 20, 3)]
public Vector2Int vector2IntStep3;

[MinMaxSlider(-1f, 3f)]
public Vector2 vector2Free;

[MinMaxSlider(0, 20)]
public Vector2Int vector2IntFree;

[field: SerializeField, MinMaxSlider(-100f, 100f)]
public Vector2 OuterRange { get; private set; }

[SerializeField, MinMaxSlider(nameof(GetOuterMin), nameof(GetOuterMax), 1)] public Vector2Int _innerRange;

private float GetOuterMin() => OuterRange.x;
private float GetOuterMax() => OuterRange.y;

[field: SerializeField]
public float DynamicMin { get; private set; }
[field: SerializeField]
public float DynamicMax { get; private set; }

[SerializeField, MinMaxSlider(nameof(DynamicMin), nameof(DynamicMax))] private Vector2 _propRange;
[SerializeField, MinMaxSlider(nameof(DynamicMin), 100f)] private Vector2 _propLeftRange;
[SerializeField, MinMaxSlider(-100f, nameof(DynamicMax))] private Vector2 _propRightRange;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/3da0ea31-d830-4ac6-ab1d-8305764162f5)](https://github.com/TylerTemp/SaintsField/assets/6391063/2ffb659f-a5ed-4861-b1ba-65771db5ab47)

**Unit**

`MinMaxSlider` supports `Unit`, allowing its values to be displayed in a different unit while remaining serialized in the base unit. The slider bounds and step are specified in the base unit.

```csharp
// Values and slider settings use ratios; the inspector displays percentages.
[MinMaxSlider(0f, 1f, 0.05f), Unit(EUnit.Ratio, EUnit.Percent), BelowText("$" + nameof(normalizedWindow))]
public Vector2 normalizedWindow = new Vector2(0.25f, 0.75f);
```

[![video](https://github.com/user-attachments/assets/8658d5fe-a3b9-41c3-88bf-c6757d7c2264)](https://github.com/user-attachments/assets/b1cc94cb-7bf0-4303-a19d-5fba31867288)

`MinMaxSlider` can work with `ShowInInspector`

```csharp
[ShowInInspector, MinMaxSlider(-1f, 3f, 0.3f)]
private Vector2 ShowVector2Step03
{
    get => vector2Step03;
    set => vector2Step03 = value;
}
```

![](https://github.com/user-attachments/assets/d773165a-8c60-422d-8e6b-a8417810f80b)

`MinMaxSlider` can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private Vector2Int MinMaxV2([MinMaxSlider(-10, 10)] Vector2Int minMax) => minMax;

[ShowInInspector]
private Vector2Int MinMaxV2([MinMaxSlider(-10, 10)] Vector2Int minMax) => minMax;
```

![](https://github.com/user-attachments/assets/7862cf54-e594-4a15-a0e8-1b6cac8ed746)

#### `ProgressBar` ####

A progress bar for `float` or `int` field. This behaves like a slider but more fancy.

Note: Unlike NaughtyAttributes (which is read-only), this **is interactable**.

Parameters:

*   (Optional) `float minValue=0` | `string minCallback=null`: minimum value of the slider
*   `float maxValue=100` | `string maxCallback=null`: maximum value of the slider
*   `float step=-1`: the growth step of the slider, `<= 0` means no limit.
*   `EColor color=EColor.OceanicSlate`: filler color
*   `EColor backgroundColor=EColor.CharcoalGray`: background color
*   `string colorCallback=null`: a callback or property name for the filler color. The function must return a `EColor`, `Color`, a name of `EColor`/`Color`, or a hex color string (starts with `#`). This will override `color` parameter.
*   `string backgroundColorCallback=null`: a callback or property name for the background color.
*   `string titleCallback=null`: a callback for displaying the title. The function signature is:

    ```csharp
    string TitleCallback(float curValue, float min, float max, string label);
    ```

    rich text is not supported here

```csharp
using SaintsField;

[ProgressBar(10)] public int myHp;
// control step for float rather than free value
[ProgressBar(0, 100f, step: 0.05f, color: EColor.Blue)] public float myMp;

[Space]
public int minValue;
public int maxValue;

[ProgressBar(nameof(minValue)
        , nameof(maxValue)  // dynamic min/max
        , step: 0.05f
        , backgroundColorCallback: nameof(BackgroundColor)  // dynamic background color
        , colorCallback: nameof(FillColor)  // dynamic fill color
        , titleCallback: nameof(Title)  // dynamic title, does not support rich label
    ),
]
[NoLabel]  // make this full width
public float fValue;

private EColor BackgroundColor() => fValue <= 0? EColor.Brown: EColor.CharcoalGray;

private Color FillColor() => Color.Lerp(Color.yellow, EColor.Green.GetColor(), Mathf.Pow(Mathf.InverseLerp(minValue, maxValue, fValue), 2));

private string Title(float curValue, float min, float max, string label) => curValue < 0 ? $"[{label}] Game Over: {curValue}" : $"[{label}] {curValue / max:P}";
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/74085d85-e447-4b6b-a3ff-1bd2f26c5d73)](https://github.com/TylerTemp/SaintsField/assets/6391063/11ad0700-32ba-4280-ae7b-6b6994c9de83)

`ProgressBar` can work with `ShowInInspector`

```csharp
[ShowInInspector, ProgressBar(0, 10)]
public int ShowMyHp
{
    get => myHp;
    set => myHp = value;
}
```

![](https://github.com/user-attachments/assets/28504546-fd72-41ee-8451-1fa45a5e9c32)

`ProgressBar` can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
private int ProgressBar([ProgressBar(0, 10)] int hp) => hp;

[Button]
private int ProgressBar([ProgressBar(0, 10)] int hp) => hp;
```

![](https://github.com/user-attachments/assets/d7c7a763-91b9-4b3f-a30b-94ef8f60c65d)

### Animation ###

#### `AnimatorParam` ####

A dropdown selector for an animator parameter.

*   `string animatorName=null`

    name of the animator. When omitted, it will try to get the animator from the current component

*   (Optional) `AnimatorControllerParameterType animatorParamType`

    type of the parameter to filter

```csharp
using SaintsField;

[field: SerializeField]
public Animator Animator { get; private set;}

[AnimatorParam(nameof(Animator))]
private string animParamName;

[AnimatorParam(nameof(Animator))]
private int animParamHash;
```

![animator_params](https://github.com/TylerTemp/SaintsField/assets/6391063/3cd5fb6d-1a75-457c-9bbd-e1e6b377a83c)

It works with `ShowInInspector`:

```csharp
[ShowInInspector, AnimatorParam(nameof(MyAnimator))]
public int ShowAnimParamHash
{
    get => animParamHash;
    set => animParamHash = value;
}
```

![](https://github.com/user-attachments/assets/099db2e9-8681-4626-afca-f5a6084fd8f5)

```csharp
[ShowInInspector]
[AnimatorParam]
private int ShowAnimatorParam([AnimatorParam] string animName) => Animator.StringToHash(animName);

[Button]
[AnimatorParam]
private int ShowAnimatorParam([AnimatorParam] string animName) => Animator.StringToHash(animName);
```

![](https://github.com/user-attachments/assets/8ca9967d-71d2-4b2f-8ab5-20110853550f)

#### `AnimatorState` ####

A dropdown selector for animator state.

*   `string animatorName=null`

    name of the animator. When omitted, it will try to get the animator from the current component

to get more useful info from the state, you can use `AnimatorStateBase`/`AnimatorState` type instead of `string` type.

`AnimatorStateBase` has the following properties:

*   `int layerIndex` index of layer
*   `int stateNameHash` hash value of state
*   `string stateName` actual state name
*   `float stateSpeed` the `Speed` parameter of the state
*   `string stateTag` the `Tag` of the state
*   `string[] subStateMachineNameChain` the substate machine hierarchy name list of the state

`AnimatorState` added the following attribute(s):

*   `AnimationClip animationClip` is the actual animation clip of the state (can be null). It has a `length` value for the length of the clip. For more detail see [Unity Doc of AnimationClip](https://docs.unity3d.com/ScriptReference/AnimationClip.html)

Special Note: using `AniamtorState`/`AnimatorStateBase` with `OnValueChanged`, you will get a `AnimatorState` on the callback.

```csharp
using SaintsField;

[AnimatorState]
public string stateName;

[AnimatorState(nameof(MyAnimator))]  // you can specific an animator
public AnimatorState state;

public AnimatorStateBase stateBase;
```

![animator_state](https://github.com/user-attachments/assets/6c4b972a-a69e-4890-9b67-a0d141eefed7)

It works with `ShowInInspector`:

```csharp
[ShowInInspector]
private AnimatorState ShowAnimatorState
{
    get => animatorState;
    set => animatorState = value;
}
```

![](https://github.com/user-attachments/assets/33d72883-7a80-4876-a3ac-4eda5c0fe06c)

It works with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
[AnimatorState]
private string ShowAnimatorState([AnimatorState] string animName) => animName;

[Button]
[AnimatorState]
private string ShowAnimatorState([AnimatorState] string animName) => animName;
```

![](https://github.com/user-attachments/assets/cae46858-ca50-44fc-b37e-38a03de83978)

#### `CurveRange` ####

A curve drawer for `AnimationCurve` which allow to set bounds and color

Override 1:

*   `Vector2 min = Vector2.zero` bottom left for bounds
*   `Vector2 max = Vector2.one` top right for bounds
*   `EColor color = EColor.Green` curve line color

Override 2:

*   `float minX = 0f` bottom left x for bounds
*   `float minY = 0f` bottom left y for bounds
*   `float maxX = 1f` top right x for bounds
*   `float maxY = 1f` top right y for bounds
*   `EColor color = EColor.Green` curve line color

```csharp
using SaintsField;

[CurveRange(-1, -1, 1, 1)]
public AnimationCurve curve;

[CurveRange(EColor.Orange)]
public AnimationCurve curve1;

[CurveRange(0, 0, 5, 5, EColor.Red)]
public AnimationCurve curve2;
```

![curverange](https://github.com/TylerTemp/SaintsField/assets/6391063/7c10ebb4-ab93-4192-ad05-5e2c3addcfe9)

It works with `ShowInInspector`:

```csharp
[ShowInInspector, CurveRange(EColor.Orange)]
public AnimationCurve ShowCurve1
{
    get => curve1;
    set => curve1 = value;
}
```

![](https://github.com/user-attachments/assets/ffb9ad62-8c09-486f-b4a6-b128e4cdd132)

It works with `ShowInInspector`/`Button` parameters and return value

```csharp
[ShowInInspector]
[CurveRange(EColor.Aquamarine)]
private AnimationCurve ShowCurveRange([CurveRange(EColor.YellowNice)] AnimationCurve animCurve) => animCurve;

[Button]
[CurveRange(EColor.Aquamarine)]
private AnimationCurve ShowCurveRange([CurveRange(EColor.YellowNice)] AnimationCurve animCurve) => animCurve;
```

![](https://github.com/user-attachments/assets/1c431f75-6ad2-4c94-b0d6-46a8ea76d37c)

### Auto Getter ###

#### Overview ####

You can change the default behavior of these attributes using `Tools` - `Saints Field` - `Edit Config...`

All accept config `EXP` to change it's behavior independently.

`EXP` is how all the auto getters works, behaviors in the inspector. The values are:

*   `NoInitSign`: do not assign the value if the value is null on firsts rendering.
*   `NoAutoResignToValue`: do not assign the value to the correct value on the following renderings.
*   `NoAutoResignToNull`: do not assign the value to null value if the target disappears on the following renderings.
*   `NoResignButton`: when `NoAutoResign` is on, by default there will be a `reload` button when value is mismatched. Turn this on to hide the `reload` button.
*   `NoMessage`: when `NoAutoResign` and `NOResignButton` is on, by default there will be an error box when value is mismatched. Turn this on to hide the error message.
*   `NoPicker`: this will remove the custom picker. This is on by default (if you do not pass `EXP` as first argument) to keep the consistency.
*   `KeepOriginalPicker`: UI Toolkit only. By default, when a custom picker is shown, Unity's default picker will hide. This will keep Unity's picker together.
*   `ForceReOrder`: Force the auto-getters to changes the order the way how the resources are found for list/array. This is useful when you want to get children of way points, as the order is important.

And some shortcut:

*   `NoAutoResign` = `NoAutoResignToValue | NoAutoResignToNull`
*   `Silent` = `NoAutoResign | NoMessage`. Useful if you want to allow you to manually assign a different value with no buttons and error box.
*   `JustPicker` = `NoInitSign | NoAutoResignToValue | NoAutoResignToNull | NoResignButton | NoMessage`. Do nothing but just give you a picker with matched targets.
*   `Message` = `NoAutoResignToValue | NoAutoResignToNull | NoResignButton`. Just give an error message if target is mismatched.

#### `GetComponent` ####

Automatically assign a component to a field, if the field value is null and the component is already attached to current target. (First one found will be used)

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   `Type compType = null`

    The component type to assign. If null, it'll use the field type.

*   `string groupBy = ""`

    For error message grouping.

*   AllowMultiple: No

```csharp
using SaintsField;

[GetComponent] public BoxCollider otherComponent;
[GetComponent] public GameObject selfGameObject;  // get the GameObject itself
[GetComponent] public RectTransform selfRectTransform;  // useful for UI

[GetComponent] public GetComponentExample selfScript;  // yeah you can get your script itself
[GetComponent] public Dummy otherScript;  // other script
```

![get_component](https://github.com/TylerTemp/SaintsField/assets/6391063/a5e9ca85-ab23-4b4a-b228-5d19c66c4052)

#### `GetComponentInChildren`/`GetInChildren` ####

Automatically assign a component to a field, if the field value is null and the component is already attached to itself or its child GameObjects. (First one found will be used)

NOTE: Like `GetComponentInChildren` by Unity, this **will** check the target object itself.

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   `bool includeInactive = false`

    Should inactive children be included? `true` to include inactive children.

*   `Type compType = null`

    The component type to sign. If null, it'll use the field type.

*   `bool excludeSelf = false`

    When `true`, skip checking the target itself.

*   `string groupBy = ""`

    For error message grouping.

*   Allow Multiple: No

`GetInChildren` by default does **NOT** check the target object itself, and does **INCLUDE** inactive objects.

```csharp
using SaintsField;

[GetComponentInChildren] public BoxCollider childBoxCollider;
// by setting compType, you can assign it as a different type
[GetComponentInChildren(compType: typeof(Dummy))] public BoxCollider childAnotherType;
// and GameObject field works too
[GetComponentInChildren(compType: typeof(BoxCollider))] public GameObject childBoxColliderGo;
```

![get_component_in_children](https://github.com/TylerTemp/SaintsField/assets/6391063/854aeefc-6456-4df2-a4a7-40a5cd5e2290)

#### `GetComponentInParent` / `GetComponentInParents` ####

Automatically assign a component to a field, if the field value is null and the component is already attached to its parent GameObject(s). (First one found will be used)

Note:

1.  Like Unity's `GetComponentInParent`, this **will** check the target object itself.
2.  `GetComponentInParent` will only check the target & its direct parent. `GetComponentInParents` will search all the way up to the root.

Parameters:

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   (For `GetComponentInParents` only) `bool includeInactive = false`

    Should inactive GameObject be included? `true` to include inactive GameObject.

    Note: **only `GetComponentInParents` has this parameter!**

*   `Type compType = null`

    The component type to sign. If null, it'll use the field type.

*   `string groupBy = ""`

    For error message grouping.

*   AllowMultiple: No

```csharp
using SaintsField;

[GetComponentInParent] public SpriteRenderer directParent;  // equals [GetByXPath("//parent::")]
[GetComponentInParent(typeof(SpriteRenderer))] public GameObject directParentDifferentType;  // equals [GetByXPath("//parent::/[@GetComponent(SpriteRenderer)]")]
[GetComponentInParent] public BoxCollider directNoSuch;

[GetComponentInParents] public SpriteRenderer searchParent;  // equals [GetByXPath("//ancestor::")]
[GetComponentInParents(compType: typeof(SpriteRenderer))] public GameObject searchParentDifferentType;
[GetComponentInParents] public BoxCollider searchNoSuch;
```

![get_component_in_parents](https://github.com/TylerTemp/SaintsField/assets/6391063/02836529-1aff-4bc9-b849-203d7bdaad21)

#### `FindObjectsByType`/`GetInScene` ####

Automatically assign a component to a field, if the field value is null and the component is in the currently opened scene. (First one found will be used)

(Old Name: `GetComponentInScene`)

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   `Type type = null`

    The component type to assign. If null, it'll use the field type.

*   `bool findObjectsInactive = false`

    Should inactive GameObject be included? `true` to include inactive GameObject.

*   `string groupBy = ""`

    For error message grouping.

*   Allow Multiple: Yes

`[GetInScene(bool includeInactive = true, Type compType = null, string groupBy = "")]` is an alias of `FindObjectsByType(null, true)`

```csharp
using SaintsField;

[GetComponentInScene] public Dummy dummy;
// by setting compType, you can assign it as a different type
[GetComponentInScene(compType: typeof(Dummy))] public RectTransform dummyTrans;
// and GameObject field works too
[GetComponentInScene(compType: typeof(Dummy))] public GameObject dummyGo;
```

![get_component_in_scene](https://github.com/TylerTemp/SaintsField/assets/6391063/95a008a2-c7f8-4bc9-90f6-57c58724ebaf)

#### `GetPrefabWithComponent` ####

Automatically assign a prefab to a field, if the field value is null and the prefab has the component. (First one found will be used)

Recommended to use it with `FieldType`!

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   `Type compType = null`

    The component type to sign. If null, it'll use the field type.

*   `string groupBy = ""`

    For error message grouping.

*   Allow Multiple: Yes

```csharp
using SaintsField;

[GetPrefabWithComponent] public Dummy dummy;
// get the prefab itself
[GetPrefabWithComponent(compType: typeof(Dummy))] public GameObject dummyPrefab;
// works so good with `FieldType`
[GetPrefabWithComponent(compType: typeof(Dummy)), FieldType(typeof(Dummy))] public GameObject dummyPrefabFieldType;
```

![get_prefab_with_component](https://github.com/TylerTemp/SaintsField/assets/6391063/07eae93c-d2fc-4641-b71f-55a98f17b360)

#### `GetScriptableObject` ####

Automatically assign a `ScriptableObject` file to this field. (First one found will be used)

Recommended to use it with `Expandable`!

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

    Note: You can change the default behavior of these attributes using `Window/Saints/Create or Edit SaintsField Config`

*   `string pathSuffix=null` the path suffix for this `ScriptableObject`. `null` for no limit. for example: if it's `/Resources/mySo`, it will only assign the file whose path is ends with `/Resources/mySo.asset`, like `Assets/proj/Resources/mySo.asset`
*   Allow Multiple: Yes

```csharp
using SaintsField;

[GetScriptableObject] public Scriptable mySo;
[GetScriptableObject("RawResources/ScriptableIns")] public Scriptable mySoSuffix;
```

![GetScriptableObject](https://github.com/TylerTemp/SaintsField/assets/6391063/191c3b4b-a58a-4475-80cd-3dbc809a9511)

#### `GetInSiblings` ####

Automatically assign a sibling target.

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.

*   `bool includeInactive = true`

    Should inactive GameObject be included? `true` to include inactive GameObject.

*   `Type compType = null`

    The component type to assign. If null, it'll use the field type.

*   Allow Multiple: Yes

```csharp
using SaintsField;

[GetInSiblings] public SpriteRenderer sr;
[GetInSiblings] public SpriteRenderer[] srArray;
```

![](https://github.com/user-attachments/assets/8a84d719-9da9-426f-89e5-f09ac96a2952)

#### `GetByXPath` ####

Note: You can change the default behavior of these attributes using `Edit/Project Settings/SaintsField/Config`

Please read `Saints XPath-like Syntax` section for more information.

**Parameters**

*   (Optional) `EXP config`: config tweak
*   `string path...`: resource searching paths.

    Using `$` as a start to get a path from a callback/property/field.

*    Allow multiple: Yes. With multiple decorators, all results from each decorator will be used.

Showcase:

```csharp
// get the main camera from scene
[GetByXPath("scene:://[@Tag = MainCamera]")] public Camera mainCamera;

// only allow the user to pick from the target folder, which the `Hero` script returns `isAvaliable` as true
[GetByXPath(EXP.JustPicker, "assets::/Art/Heros/*.prefab/@{GetComponent(Hero)}[@{isAvaliable}]/@{gameObject}")]
public GameObject[] heroPrefabs;

// get all prefabs under `Art/Heros` AND `Art/Monsters`
[GetByXPath("assets::/Art/Heros/*.prefab")]
[GetByXPath("assets::/Art/Monsters/*.prefab")]
public GameObject[] entityPrefabs;

// callback: auto find a resource depending on another resource
public Sprite normalIcon;
[GetByXPath("$" + nameof(EditorGetFallbackXPath))]
public Sprite alternativeIcon;

public string EditorGetFallbackXPath() => normalIcon == null
    ? ""
    : $"assets::/Alternative/{AssetDatabase.GetAssetPath(normalIcon)["Assets/".Length..]}";
```

#### `GetMainCamera` ####

Get main camera (or a gameObject/Component with main camera) from the current scene.

This looks for scene object with `Camera` component and `MainCamera` tag. (This is an alias of `[GetByXPath("scene:://@{GetComponent(Camera)}[@{tag} = 'MainCamera']")]`)

```csharp
using SaintsField;

// Get Main Camera
[GetMainCamera] public Camera mainCameraComp;
// Get the transform that has the main camera
[GetMainCamera] public Transform mainCameraTrans;
```

#### `AddComponent` ####

Automatically add a component to the current target if the target does not have this component. (This will not assign the component added)

Recommended to use it with `GetComponent`!

*   `Type compType = null`

    The component type to add. If null, it'll use the field type.

*   `string groupBy = ""`

    For error message grouping.

*   AllowMultiple: Yes

```csharp
using SaintsField;

[AddComponent, GetComponent] public Dummy dummy;
[AddComponent(typeof(BoxCollider)), GetComponent] public GameObject thisObj;
```

![add_component](https://github.com/TylerTemp/SaintsField/assets/6391063/84002879-875f-42aa-9aa0-cca8961f6b2c)

#### `FindComponent` ####

**Deprecated**: use `GetByXPath` instead.

Automatically find a component under the current target. This is very similar to Unity's [`transform.Find`](https://docs.unity3d.com/ScriptReference/Transform.Find.html), except it accepts many paths, and it's returning value is not limited to `transform`

*   (Optional) `EXP config`: config. See `Saints XPath-like Syntax` section for more information.
*   `string path` a path to search
*   `params string[] paths` more paths to search
*   AllowMultiple: Yes but not necessary

```csharp
using SaintsField;

[FindComponent("sub/dummy")] public Dummy subDummy;
[FindComponent("sub/dummy")] public GameObject subDummyGo;
[FindComponent("sub/noSuch", "sub/dummy")] public Transform subDummyTrans;
```

![find_component](https://github.com/TylerTemp/SaintsField/assets/6391063/6620e643-3f8a-4c33-a136-6cbfc889d2ac)

#### `GetComponentByPath` ####

**Deprecated**: use `GetByXPath` instead.

Automatically assign a component to a field by a given path.

*   (Optional)`EGetComp config`

    Options are:

    *   `EGetComp.ForceResign`: when the target changed (e.g. you delete/create one), automatically resign the new correct component.
    *   `EGetComp.NoResignButton`: do not display a re-sign button when the target mismatches.

*   `string paths...`

    Paths to search.

*   AllowMultiple: Yes. But not necessary.

The `path` is a bit like html's `XPath` but with less function:

| Path            | Meaning                                                        |
|-----------------|----------------------------------------------------------------|
| `/`             | Separator. Using at start means the root of the current scene. |
| `//`            | Separator. Any descendant children                             |
| `.`             | Node. Current node                                             |
| `..`            | Node. Parent node                                              |
| `*`             | All nodes                                                      |
| name            | Node. Any nodes with this name                                 |
| `[last()]`      | Index Filter. Last of results                                  |
| `[index() > 1]` | Index Filter. Node index that is greater than 1                |
|  `[0]`          | Index Filter. First node in the results                        |

For example:

*   `./sth` or `sth`: direct child object of current object named `sth`
*   `.//sth`: any descendant child under current. (descendant::sth)
*   `..//sth`: first go to parent, then find the direct child named `sth`
*   `/sth`: top level node in current scene named `sth`
*   `//sth`: first go to top level, then find the direct child named `sth`
*   `///sth`: first go to top level, then find any node named `sth`
*   `./get/sth[1]`: the child named `get` of current node, then the second node named `sth` in the direct children list of `get`

```csharp
using SaintsField;

// starting from root, search any object with name "Dummy"
[GetComponentByPath("///Dummy")] public GameObject dummy;
// first child of current object
[GetComponentByPath("./*[1]")] public GameObject direct1;
// child of current object which has index greater than 1
[GetComponentByPath("./*[index() > 1]")] public GameObject directPosTg1;
// last child of current object
[GetComponentByPath("./*[last()]")] public GameObject directLast;
// re-sign the target if mis-match
[GetComponentByPath(EGetComp.NoResignButton | EGetComp.ForceResign, "./DirectSub")] public GameObject directSubWatched;
// without "ForceResign", it'll display a reload button if mis-match
// with multiple paths, it'll search from left to right
[GetComponentByPath("/no", "./DirectSub1")] public GameObject directSubMulti;
// if no match, it'll show an error message
[GetComponentByPath("/no", "///sth/else/../what/.//ever[last()]/goes/here")] public GameObject notExists;
```

![get_component_by_path](https://github.com/TylerTemp/SaintsField/assets/6391063/a0fdca83-0c96-4d57-9c9d-989efbac0f07)

### Validate & Restrict ###

#### `FieldType` ####

Ask the inspector to display another type of field rather than the field's original type.

This is useful when you want to have a `GameObject` prefab, but you want this target prefab to have a specific component (e.g. your own `MonoScript`, or a `ParticalSystem`). By using this you force the inspector to assign the required object that has your expected component but still gives you the original typed value to field.

This can also be used when you just want a type reference to a prefab, but Unity does not allow you to pick a prefab because "performance consideration".

Overload:

*   `FieldTypeAttribute(Type compType, EPick editorPick = EPick.Assets | EPick.Scene, bool customPicker = true)`
*   `FieldTypeAttribute(Type compType, bool customPicker)`
*   `FieldTypeAttribute(EPick editorPick = EPick.Assets | EPick.Scene, bool customPicker = true)`

For each argument:

*   `Type compType` the type of the component you want to pick. `null` for using current type
*   `EPick editorPick` where you want to pick the component. Options are:
    *   `EPick.Assets` for assets
    *   `EPick.Scene` for scene objects

    For the default Unity picker: if no `EPick.Scene` is set,  will not show the scene objects. However, omit `Assets` will still show the assets. This limitation is from Unity's API.

    The custom picker does **NOT** have this limitation.
*   `customPicker` show an extra button to use a custom picker. Disable this if you have serious performance issue.

*   AllowMultiple: No

```csharp
using SaintsField;

[SerializeField, FieldType(typeof(SpriteRenderer))]
private GameObject _go;

[SerializeField, FieldType(typeof(FieldTypeExample))]
private ParticleSystem _ps;

// this allows you to pick a perfab with field component on, which Unity will only give an empty picker.
[FieldType(EPick.Assets)] public Dummy dummyPrefab;
```

![field_type](https://github.com/TylerTemp/SaintsField/assets/6391063/7bcc058f-5cb4-4a4f-9d8e-ec08bcb8da2c)

#### `OnValueChanged` ####

Call a function every time the field value is changed

*   `string callback` the callback function name

    It'll try to pass the new value and the index (only if it's in an array/list). You can set the corresponding parameter in your callback if you want to receive them.

*   Allow Multiple: Yes

Special Note: `AnimatorState` will have a different `OnValueChanged` parameter passed in. See `AnimatorState` for more detail.

**Known Issue**:

Unity changed how the `TrackPropertyValue` and `RegisterValueChangeCallback` works. Using on a `SerializeReference`, you can still get the correct callback, but the callback will happen multiple times for one change.

Using `OnValueChanged` on an array/list of `SerializeReference` can cause some problem when you add/remove an element: the `Console` will give error, and the inspector view will display incorrect data. Selecting out then selecting back will fix this issue.
However, you can just switch back to the old way if you do not care about the field change in the reference field. (Because Unity, still, does not fix related issues about property tracking...)

These two issues can not be fixed unless Unity fixes it.

See: [1](https://issuetracker.unity3d.com/issues/visualelements-that-use-trackpropertyvalue-keep-tracking-properties-when-they-are-removed), [2](https://issuetracker.unity3d.com/issues/visualelement-dot-trackpropertyvalue-doesnt-invoke-the-callback-when-the-property-is-under-serializereference-and-serializefield-attributes)

```csharp
using SaintsField;

// no params
[OnValueChanged(nameof(Changed))]
public int value;
private void Changed()
{
    Debug.Log($"changed={value}");
}

// with params to get the new value
[OnValueChanged(nameof(ChangedAnyType))]
public GameObject go;

// it will pass the index too if it's inside an array/list
[OnValueChanged(nameof(ChangedAnyType))]
public SpriteRenderer[] srs;

// it's ok to set it as the super class
private void ChangedAnyType(object anyObj, int index=-1)
{
    Debug.Log($"changed={anyObj}@{index}");
}
```

You can use static method too (see the syntax in the end of the document)

```csharp
// Call `Debug.Log(oj)` on changed
[OnValueChanged(":Debug.Log")] public Object oj;
```

**List/Array Change**

> [!IMPORTANT]
> Enable `SaintsEditor` before using this feature

If you have `SaintsEditor` enabled, `OnValueChanged` can response to element add/remove.

For add element, it uses the same signature.

For remove element, it uses

```csharp
MyCallback(MyType arrayOrListType, int negativeCount);
```

*   `MyType arrayOrListType`: the array/list field. Need to be the same as you announced.
*   `negativeCount`: a negative number to present how many elements has been removed.

```csharp
// Enable `SaintsEditor` before trying this example
using SaintsField;

[OnValueChanged(nameof(OnArrayChanged))] public string[] arrayChanged;

private void OnArrayChanged(string content, int index)
{
    Debug.Log($"array[{index}]={content}");
}

private void OnArrayChanged(string[] arrayItself, int removedCount)
{
    Debug.Log($"array.length removed {-removedCount}, current length={arrayItself.Length}");
}
```

Output:

```
// Click the `+` button
array[1]=Something
// Click the `+` button
array[2]=Something
// Input `1` in the size input in array/list drawer
array.length removed 2, current length=1
// Input `5` in the size input in array/list drawer
array[1]=Something
array[2]=Something
array[3]=Something
array[4]=Something
// Click the `-` button
array.length removed 1, current length=4
```

#### `OnArraySizeChanged` ####

> [!CAUTION]
> Deprecated. Use `OnValueChanged` instead.

> [!IMPORTANT]
> Enable `SaintsEditor` before using

~~`OnValueChanged` can not detect if an array/list is changed in size.~~ `OnArraySizeChanged` attribute will call a callback for that.

~~Using it together with `OnValueChanged` to get all changing notification for an array/list.~~

Parameters:

*   `string callback`: the callback function when the size changed.
*   Allow Multiple: No

```csharp
using SaintsField;  // namespace for OnValueChanged
using SaintsField.Playa;  // namespace for OnArraySizeChanged

[Serializable]
public class MyClass  // generic class change is also detectable
{
    public string unique;
}

[OnValueChanged(nameof(ValueChanged))]  // optional
[OnArraySizeChanged(nameof(SizeChanged))]
public MyClass[] myClasses;

public void ValueChanged(MyClass myClass, int index) => Debug.Log($"OnValueChanged: {myClass.unique} at {index}");

// if you do not care about values, just omit the parameters
public void SizeChanged(IReadOnlyList<MyClass> myClassNewValues) => Debug.Log($"OnArraySizeChanged {myClassNewValues.Count}: {string.Join("; ", myClassNewValues.Select(each => each?.unique))}");
```

#### `ReadOnly`/`DisableIf`/`EnableIf` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

A tool to set field enable/disable status. Supports callbacks (function/field/property) and **enum** types. by using multiple arguments and decorators, you can make logic operation with it.

`ReadOnly` equals `DisableIf`, `EnableIf` is the opposite of `DisableIf`

Arguments:

For callback (functions, fields, properties):

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition. For more information, see `Callback` section

*   AllowMultiple: Yes

For `ReadOnly`/`DisableIf`: The field will be disabled if **ALL** condition is true (`and` operation)

For `EnableIf`: The field will be enabled if **ANY** condition is true (`or` operation)

For multiple attributes: The field will be disabled if **ANY** condition is true (`or` operation)

Logic example:

*   `EnableIf(A)` == `DisableIf(!A)`
*   `EnableIf(A, B)` == `EnableIf(A || B)` == `DisableIf(!(A || B))` == `DisableIf(!A && !B)`
*   `[EnableIf(A), EnableIf(B)]` == `[DisableIf(!A), DisableIf(!B)]` == `DisableIf(!A || !B)`

A simple example:

```csharp
using SaintsField;

[ReadOnly(nameof(ShouldBeDisabled))] public string disableMe;

private bool ShouldBeDisabled()  // change the logic here
{
    return true;
}

// This also works on static/const callbacks using `$:`
[DisableIf("$:" + nameof(Util) + "." + nameof(Util._shouldDisable))] public int disableThis;
// you can put this under another file like `Util.cs`
public static class Util
{
    public static bool _shouldDisable;
}
```

It also supports `enum` types. The syntax is like this:

```csharp
using SaintsField;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}
public EnumToggle enum1;
[ReadOnly(nameof(enum1), EnumToggle.On)] public string enumReadOnly;
```

A more complex example:

```csharp
using SaintsField;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}

public EnumToggle enum1;
public EnumToggle enum2;
public bool bool1;
public bool bool2() {
    return true;
}

// example of checking two normal callbacks and two enum callbacks
[EnableIf(nameof(bool1), nameof(bool2), nameof(enum1), EnumToggle.On, nameof(enum2), EnumToggle.On)] public string bool12AndEnum12;
```

A more complex example about logic operation:

```csharp
using SaintsField;

[ReadOnly] public string directlyReadOnly;

[SerializeField] private bool _bool1;
[SerializeField] private bool _bool2;
[SerializeField] private bool _bool3;
[SerializeField] private bool _bool4;

[SerializeField]
[ReadOnly(nameof(_bool1))]
[ReadOnly(nameof(_bool2))]
[LabelText("readonly=1||2")]
private string _ro1and2;


[SerializeField]
[ReadOnly(nameof(_bool1), nameof(_bool2))]
[LabelText("readonly=1&&2")]
private string _ro1or2;


[SerializeField]
[ReadOnly(nameof(_bool1), nameof(_bool2))]
[ReadOnly(nameof(_bool3), nameof(_bool4))]
[LabelText("readonly=(1&&2)||(3&&4)")]
private string _ro1234;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/e267567b-469c-4156-a82c-82f21fc43021)](https://github.com/TylerTemp/SaintsField/assets/6391063/6761a0f2-07c2-4252-9dd0-c1a60091a891)

EMode example:

```csharp
using SaintsField;

public bool boolVal;

[DisableIf(EMode.Edit)] public string disEditMode;
[DisableIf(EMode.Play)] public string disPlayMode;

[DisableIf(EMode.Edit, nameof(boolVal))] public string disEditAndBool;
[DisableIf(EMode.Edit), DisableIf(nameof(boolVal))] public string disEditOrBool;

[EnableIf(EMode.Edit)] public string enEditMode;
[EnableIf(EMode.Play)] public string enPlayMode;

[EnableIf(EMode.Edit, nameof(boolVal))] public string enEditOrBool;
// dis=!editor || dis=!bool => en=editor&&bool
[EnableIf(EMode.Edit), EnableIf(nameof(boolVal))] public string enEditAndBool;
```

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

It works with `ShowInInspector` & `Button`

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[DisableIf] public int[] justDisable;
[EnableIf] public int[] justEnable;

[DisableIf(nameof(boolValue))] public int[] disableIf;
[EnableIf(nameof(boolValue))] public int[] enableIf;

[DisableIf(EMode.Edit)] public int[] disableEdit;
[DisableIf(EMode.Play)] public int[] disablePlay;
[EnableIf(EMode.Edit)] public int[] enableEdit;
[EnableIf(EMode.Play)] public int[] enablePlay;

[Button, DisableIf(nameof(boolValue))] private void DisableIfBtn() => Debug.Log("DisableIfBtn");
[Button, EnableIf(nameof(boolValue))] private void EnableIfBtn() => Debug.Log("EnableIfBtn");
[Button, DisableIf(EMode.Edit)] private void DisableEditBtn() => Debug.Log("DisableEditBtn");
[Button, DisableIf(EMode.Play)] private void DisablePlayBtn() => Debug.Log("DisablePlayBtn");
[Button, EnableIf(EMode.Edit)] private void EnableEditBtn() => Debug.Log("EnableEditBtn");
[Button, EnableIf(EMode.Play)] private void EnablePlayBtn() => Debug.Log("EnablePlayBtn");
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/b57f3a65-fad3-4de6-975f-14b945c85a30)

#### `FieldEnableIf`/`FieldDisableIf`/`FieldReadOnly` ####

Like `EnableIf`/`DisableIf`, but:

1.  When using on array/list, it works on every element of array/list rather than array/list itself
2.  Only works on serialized field, not work with `ShowInInspector`, `Button`
3.  Using on a single serialized field, it works just like `EnableIf`/`DisableIf`

This can be helpful if you can not enable SaintsEditor.

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

```csharp
// Control by field/property
public bool enable;
[FieldEnableIf(nameof(enable))] public string byField;

// Control by callback
[FieldEnableIf(nameof(ShouldEnable))] public string byCallback;
// You can omit the parameter if you do not need it
public bool ShouldEnable(string input) => input.Length < 6;

[FieldEnableIf(nameof(ShouldEnableElement))] public string[] forArray;
public bool ShouldEnableElement(string element, int index) => index % 2 == 0;
```


#### `InputEnableIf`/`InputDisableIf`/`InputReadOnly` ####

Like `EnableIf`/`DisableIf`, but it only disable the input fields.

Useful if you want to combine it with `PrefixToggle`, `AboveButton`, `BeblowButton` so these control will not get disabled together.

It shares exactly the same syntax as `EnableIf`/`DisableIf`

Example of only disable the field

```csharp
using SaintsField;

public bool disableMe;

[InputDisableIf(nameof(disableMe))]
[AboveButton(":Debug.Log")]
[BelowButton(":Debug.Log")]
[PostFieldButton(":Debug.Log", "L")]
[PrefixToggle(nameof(useHp))]
public int myField;
```

[![video](https://github.com/user-attachments/assets/e01f03d5-7f3e-4701-85bd-83f45c6ef9ce)](https://github.com/user-attachments/assets/45d313d0-280b-43b3-8c53-7e6967cb83e1)

work with PrefixToggle:

```csharp
using SaintsField;

// Example: useful with `InputEnableIf`, `InputDisableIf` to control field edit
[HideIf(true)] public bool useHp;
// only allow to edit if it's checked
[PrefixToggle(nameof(useHp)), InputEnableIf(nameof(useHp)), Range(0, 100)] public int hpValue;
```

[![video](https://github.com/user-attachments/assets/773fb404-8a9a-4f7f-b89a-c39e30564426)](https://github.com/user-attachments/assets/40b23e99-9752-4244-8125-23cbd11edf43)


#### `ShowIf`/`HideIf` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Show or hide the field based on a condition. Supports callbacks (function/field/property) and **enum** types. by using multiple arguments and decorators, you can make logic operation with it.

Arguments:

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition. For more information, see `Callback` section.

*   Allow Multiple: Yes

You can use multiple `ShowIf`, `HideIf`, and even a mix of the two.

For `ShowIf`: The field will be shown if **ALL** condition is true (`and` operation)

For `HideIf`: The field will be hidden if **ANY** condition is true (`or` operation)

For multiple attributes: The field will be shown if **ANY** condition is true (`or` operation)

For example, `[ShowIf(A...), ShowIf(B...)]` will be shown if `ShowIf(A...) || ShowIf(B...)` is true.

`HideIf` is the opposite of `ShowIf`. Please note "the opposite" is like the logic operation, like `!(A && B)` is `!A || !B`, `!(A || B)` is `!A && !B`.

*   `HideIf(A)` == `ShowIf(!A)`
*   `HideIf(A, B)` == `HideIf(A || B)` == `ShowIf(!(A || B))` == `ShowIf(!A && !B)`
*   `[Hideif(A), HideIf(B)]` == `[ShowIf(!A), ShowIf(!B)]` == `ShowIf(!A || !B)`

A simple example:

```csharp
using SaintsField.Playa;

[ShowIf(nameof(ShouldShow))]
public int showMe;

public bool ShouldShow()  // change the logic here
{
    return true;
}

// This also works on static/const callbacks using `$:`
[HideIf("$:" + nameof(Util) + "." + nameof(_shouldHide))] public int hideMe;
// you can put this under another file like `Util.cs`
public static class Util
{
    [ShowInIspector] private static bool _shouldHide;
}
```

It also supports `enum` types. The syntax is like this:

```csharp
using SaintsField.Playa;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}
public EnumToggle enum1;
[ShowIf(nameof(enum1), EnumToggle.On)] public string enum1Show;
```

A more complex example:

```csharp
using SaintsField.Playa;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}

public EnumToggle enum1;
public EnumToggle enum2;
public bool bool1;
public bool bool2 {
    return true;
}

// example of checking two normal callbacks and two enum callbacks
[ShowIf(nameof(bool1), nameof(bool2), nameof(enum1), EnumToggle.On, nameof(enum2), EnumToggle.On)] public string bool12AndEnum12;
```

A more complex example about logic operation:

```csharp
using SaintsField.Playa;

public bool _bool1;
public bool _bool2;
public bool _bool3;
public bool _bool4;

[ShowIf(nameof(_bool1))]
[ShowIf(nameof(_bool2))]
[LabelText("<color=red>show=1||2")]
public string _showIf1Or2;


[ShowIf(nameof(_bool1), nameof(_bool2))]
[LabelText("<color=green>show=1&&2")]
public string _showIf1And2;

[HideIf(nameof(_bool1))]
[HideIf(nameof(_bool2))]
[LabelText("<color=blue>show=!1||!2")]
public string _hideIf1Or2;


[HideIf(nameof(_bool1), nameof(_bool2))]
[LabelText("<color=yellow>show=!(1||2)=!1&&!2")]
public string _hideIf1And2;

[ShowIf(nameof(_bool1))]
[HideIf(nameof(_bool2))]
[LabelText("<color=magenta>show=1||!2")]
public string _showIf1OrNot2;

[ShowIf(nameof(_bool1), nameof(_bool2))]
[ShowIf(nameof(_bool3), nameof(_bool4))]
[LabelText("<color=orange>show=(1&&2)||(3&&4)")]
public string _showIf1234;

[HideIf(nameof(_bool1), nameof(_bool2))]
[HideIf(nameof(_bool3), nameof(_bool4))]
[LabelText("<color=pink>show=!(1||2)||!(3||4)=(!1&&!2)||(!3&&!4)")]
public string _hideIf1234;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/1625472e-5769-4c16-81a3-637511437e1d)](https://github.com/TylerTemp/SaintsField/assets/6391063/dc7f8b78-de4c-4b12-a383-005be04c10c0)

Example about EMode:

```csharp
using SaintsField.Playa;

public bool boolValue;

[ShowIf(EMode.Edit)] public string showEdit;
[ShowIf(EMode.Play)] public string showPlay;

[ShowIf(EMode.Edit, nameof(boolValue))] public string showEditAndBool;
[ShowIf(EMode.Edit), ShowIf(nameof(boolValue))] public string showEditOrBool;

[HideIf(EMode.Edit)] public string hideEdit;
[HideIf(EMode.Play)] public string hidePlay;

[HideIf(EMode.Edit, nameof(boolValue))] public string hideEditOrBool;
[HideIf(EMode.Edit), HideIf(nameof(boolValue))] public string hideEditAndBool;
```

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.


```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

public bool boolValue;

[PlayaHideIf] public int[] justHide;
[PlayaShowIf] public int[] justShow;

[PlayaHideIf(nameof(boolValue))] public int[] hideIf;
[PlayaShowIf(nameof(boolValue))] public int[] showIf;

[PlayaHideIf(EMode.Edit)] public int[] hideEdit;
[PlayaHideIf(EMode.Play)] public int[] hidePlay;
[PlayaShowIf(EMode.Edit)] public int[] showEdit;
[PlayaShowIf(EMode.Play)] public int[] showPlay;

[ShowInInspector, PlayaHideIf(nameof(boolValue))] public const float HideIfConst = 3.14f;
[ShowInInspector, PlayaShowIf(nameof(boolValue))] public const float ShowIfConst = 3.14f;
[ShowInInspector, PlayaHideIf(EMode.Edit)] public const float HideEditConst = 3.14f;
[ShowInInspector, PlayaHideIf(EMode.Play)] public const float HidePlayConst = 3.14f;
[ShowInInspector, PlayaShowIf(EMode.Edit)] public const float ShowEditConst = 3.14f;
[ShowInInspector, PlayaShowIf(EMode.Play)] public const float ShowPlayConst = 3.14f;

[ShowInInspector, PlayaHideIf(nameof(boolValue))] public static readonly Color HideIfStatic = Color.green;
[ShowInInspector, PlayaShowIf(nameof(boolValue))] public static readonly Color ShowIfStatic = Color.green;
[ShowInInspector, PlayaHideIf(EMode.Edit)] public static readonly Color HideEditStatic = Color.green;
[ShowInInspector, PlayaHideIf(EMode.Play)] public static readonly Color HidePlayStatic = Color.green;
[ShowInInspector, PlayaShowIf(EMode.Edit)] public static readonly Color ShowEditStatic = Color.green;
[ShowInInspector, PlayaShowIf(EMode.Play)] public static readonly Color ShowPlayStatic = Color.green;

[Button, PlayaHideIf(nameof(boolValue))] private void HideIfBtn() => Debug.Log("HideIfBtn");
[Button, PlayaShowIf(nameof(boolValue))] private void ShowIfBtn() => Debug.Log("ShowIfBtn");
[Button, PlayaHideIf(EMode.Edit)] private void HideEditBtn() => Debug.Log("HideEditBtn");
[Button, PlayaHideIf(EMode.Play)] private void HidePlayBtn() => Debug.Log("HidePlayBtn");
[Button, PlayaShowIf(EMode.Edit)] private void ShowEditBtn() => Debug.Log("ShowEditBtn");
[Button, PlayaShowIf(EMode.Play)] private void ShowPlayBtn() => Debug.Log("ShowPlayBtn");
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/eb07de01-3210-4f4b-be58-b5fadd899f1a)

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

#### `FieldShowIf` / `FieldHideIf` ####

> [!WARNING]
> Deprecated. Use `ShowIf`/`HideIf` instead.

Only use this if you can **NOT** have `SaintsEditor` enabled. If you can not use `SaintsEditor`, you should be able to use an alternative `ShowIf`/`HideIf` provided by the editor plugin you're globally using.

Show or hide the field based on a condition. Supports callbacks (function/field/property) and **enum** types. by using multiple arguments and decorators, you can make logic operation with it.

Arguments:

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition. For more information, see `Callback` section.

*   AllowMultiple: Yes

You can use multiple `FieldShowIf`, `FieldShowIf`, and even a mix of the two.

For `FieldShowIf`: The field will be shown if **ALL** condition is true (`and` operation)

For `FieldShowIf`: The field will be hidden if **ANY** condition is true (`or` operation)

For multiple attributes: The field will be shown if **ANY** condition is true (`or` operation)

For example, `[FieldShowIf(A...), FieldShowIf(B...)]` will be shown if `FieldShowIf(A...) || FieldShowIf(B...)` is true.

`FieldHideIf` is the opposite of `FieldShowIf`. Please note "the opposite" is like the logic operation, like `!(A && B)` is `!A || !B`, `!(A || B)` is `!A && !B`.

*   `FieldHideIf(A)` == `FieldShowIf(!A)`
*   `FieldHideIf(A, B)` == `FieldHideIf(A || B)` == `FieldShowIf(!(A || B))` == `FieldShowIf(!A && !B)`
*   `[FieldHideIf(A), FieldHideIf(B)]` == `[FieldShowIf(!A), FieldShowIf(!B)]` == `FieldShowIf(!A || !B)`

A simple example:

```csharp
using SaintsField;

[FieldShowIf(nameof(ShouldShow))]
public int showMe;

public bool ShouldShow()  // change the logic here
{
    return true;
}

// This also works on static/const callbacks using `$:`
[FieldHideIf("$:" + nameof(Util) + "." + nameof(_shouldHide))] public int hideMe;
// you can put this under another file like `Util.cs`
public static class Util
{
    [ShowInIspector] private static bool _shouldHide;
}
```

It also supports `enum` types. The syntax is like this:

```csharp
using SaintsField;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}
public EnumToggle enum1;
[FieldShowIf(nameof(enum1), EnumToggle.On)] public string enum1Show;
```

A more complex example:

```csharp
using SaintsField;

[Serializable]
public enum EnumToggle
{
    Off,
    On,
}

public EnumToggle enum1;
public EnumToggle enum2;
public bool bool1;
public bool bool2 {
    return true;
}

// example of checking two normal callbacks and two enum callbacks
[FieldShowIf(nameof(bool1), nameof(bool2), nameof(enum1), EnumToggle.On, nameof(enum2), EnumToggle.On)] public string bool12AndEnum12;
```

A more complex example about logic operation:

```csharp
using SaintsField;

public bool _bool1;
public bool _bool2;
public bool _bool3;
public bool _bool4;

[FieldShowIf(nameof(_bool1))]
[FieldShowIf(nameof(_bool2))]
[LabelText("<color=red>show=1||2")]
public string _showIf1Or2;


[FieldShowIf(nameof(_bool1), nameof(_bool2))]
[LabelText("<color=green>show=1&&2")]
public string _showIf1And2;

[FieldHideIf(nameof(_bool1))]
[FieldHideIf(nameof(_bool2))]
[LabelText("<color=blue>show=!1||!2")]
public string _hideIf1Or2;


[FieldHideIf(nameof(_bool1), nameof(_bool2))]
[LabelText("<color=yellow>show=!(1||2)=!1&&!2")]
public string _hideIf1And2;

[FieldShowIf(nameof(_bool1))]
[FieldHideIf(nameof(_bool2))]
[LabelText("<color=magenta>show=1||!2")]
public string _showIf1OrNot2;

[FieldShowIf(nameof(_bool1), nameof(_bool2))]
[FieldShowIf(nameof(_bool3), nameof(_bool4))]
[LabelText("<color=orange>show=(1&&2)||(3&&4)")]
public string _showIf1234;

[FieldHideIf(nameof(_bool1), nameof(_bool2))]
[FieldHideIf(nameof(_bool3), nameof(_bool4))]
[LabelText("<color=pink>show=!(1||2)||!(3||4)=(!1&&!2)||(!3&&!4)")]
public string _hideIf1234;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/1625472e-5769-4c16-81a3-637511437e1d)](https://github.com/TylerTemp/SaintsField/assets/6391063/dc7f8b78-de4c-4b12-a383-005be04c10c0)

Example about EMode:

```csharp
using SaintsField;

public bool boolValue;

[FieldShowIf(EMode.Edit)] public string showEdit;
[FieldShowIf(EMode.Play)] public string showPlay;

[FieldShowIf(EMode.Edit, nameof(boolValue))] public string showEditAndBool;
[FieldShowIf(EMode.Edit), FieldShowIf(nameof(boolValue))] public string showEditOrBool;

[FieldHideIf(EMode.Edit)] public string hideEdit;
[FieldHideIf(EMode.Play)] public string hidePlay;

[FieldHideIf(EMode.Edit, nameof(boolValue))] public string hideEditOrBool;
[FieldHideIf(EMode.Edit), HideIf(nameof(boolValue))] public string hideEditAndBool;
```

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

#### `Required` ####

Reminding a given reference type field to be required.

This will check if the field value is a `truly` value, which means:

1.  `ValuedType` like `struct` will always be `truly` because `struct` is not nullable and Unity will fill a default value for it no matter what
2.  It works on reference type and will NOT skip Unity's life-cycle null check
3.  You may not want to use it on `int`, `float` (because only `0` is not `truly`) or `bool`, but it's still allowed if you insist

If you have addressable installed, using `Required` on addressable's `AssetReference` will check if the target asset is valid

If you have `RequiredIf`, `Required` will work as a config privider instead. See `RequiredIf` section for more information.

Parameters:

*   `string errorMessage = null` Error message. Default is `{label} is required`
*   `EMessageType messageType = EMessageType.Error` Custom message type.
*   Allow Multiple: No

```csharp
using SaintsField;

[Required("Add this please!")] public Sprite _spriteImage;
// works for the property field
[field: SerializeField, Required] public GameObject Go { get; private set; }
[Required] public UnityEngine.Object _object;
[SerializeField, Required] private float _wontWork;

[Serializable]
public struct MyStruct
{
    public int theInt;
}

[Required]
public MyStruct myStruct;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/04d29948-bd1c-4448-9148-ef1103f3feab)

```csharp
[Required(messageType: EMessageType.Info)]
public GameObject empty2;
```

![Image](https://github.com/user-attachments/assets/7c099777-11f8-4d4c-8adf-8f03ce217f00)

#### `RequiredIf` ####

Like `Required`, but only required if the condition is a `truly` result.

Parameters:

Arguments:

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition.

*   Allow Multiple: Yes

You can use multiple `RequiredIf`. The field will be required if **ALL** condition is true (`and` operation)

For multiple `RequiredIf`: The field will be required if **ANY** condition is true (`or` operation)

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

You can use `Required` to change the notice message & icon. See the example below

```csharp
using SaintsField;

[Separator("Depende on other field or callback")]
public GameObject go;
[RequiredIf(nameof(go))]  // if a field is a dependence of another field
public GameObject requiredIfGo;

public int intValue;
[RequiredIf(nameof(intValue) + ">=", 0)]
public GameObject requiredIfPositive;  // if meet some condition; callback is also supported.

[Separator("EMode condition")]

[RequiredIf(EMode.InstanceInScene)]
public GameObject sceneObj;  // if it's a prefab in a scene

[Separator("Suggestion")]

// use as a notice
public Transform hand;
[RequiredIf(nameof(hand))]
[Required("It's suggested to set this field if 'hand' is set", EMessageType.Info)]  // this is now a config provider
public GameObject suggestedIfHand;

[Separator("And")]

// You can also chain multiple conditions as "and" operation
public GameObject andCondition;
[RequiredIf(EMode.InstanceInScene, nameof(andCondition))]
public GameObject instanceInSceneAndCondition;  // if it's a prefab in a scene and 'andCondition' is set

[Separator("Or")]

// You can also chain multiple RequiredIf as "or" operation
public GameObject orCondition;
public int orValue;
[RequiredIf(nameof(orCondition))]
[RequiredIf(nameof(orValue) + ">=", 0)]
public GameObject requiredOr;  // if it's a prefab in a scene and 'andCondition' is set
```

[![video](https://github.com/user-attachments/assets/1dbd5e3b-1fcd-4b79-a1e5-d990628794db)](https://github.com/user-attachments/assets/9ffd8fef-60dd-482d-b644-ec97cae76451)

#### `ValidateInput` ####

Validate the input of the field when the value changes.

*   `string callback` is the callback function to validate the data.

    **Parameters**:

    1.  If the function accepts no arguments, then no argument will be passed
    2.  If the function accepts required arguments, the first required argument will receive the field's value. If there is another required argument and the field is inside a list/array, the index will be passed.
    3.  If the function only has optional arguments, it will try to pass the field's value and index if possible, otherwise the default value of the parameter will be passed.

    **Return**:

    1.  If return type is `string`, then `null` or empty string for valid, otherwise, the string will be used as the error message
    2.  If return type is `bool`, then `true` for valid, `false` for invalid with message "\`{label}\` is invalid`"

*   AllowMultiple: Yes

```csharp
using SaintsField;

// string callback
[ValidateInput(nameof(OnValidateInput))]
public int _value;
private string OnValidateInput() => _value < 0 ? $"Should be positive, but gets {_value}" : null;

// property validate
[ValidateInput(nameof(boolValidate))]
public bool boolValidate;

// bool callback
[ValidateInput(nameof(BoolCallbackValidate))]
public string boolCallbackValidate;
private bool BoolCallbackValidate() => boolValidate;

// with callback params
[ValidateInput(nameof(ValidateWithReqParams))]
public int withReqParams;
private string ValidateWithReqParams(int v) => $"ValidateWithReqParams: {v}";

// with optional callback params
[ValidateInput(nameof(ValidateWithOptParams))]
public int withOptionalParams;

private string ValidateWithOptParams(string sth="a", int v=0) => $"ValidateWithOptionalParams[{sth}]: {v}";

// with array index callback
[ValidateInput(nameof(ValidateValArr))]
public int[] valArr;

private string ValidateValArr(int v, int index) => $"ValidateValArr[{index}]: {v}";
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/f554084c-78f3-43ca-a6ab-b3f59ecbf44c)](https://github.com/TylerTemp/SaintsField/assets/6391063/9d52e663-c9f8-430a-814c-011b17b67a86)

#### `MinValue` / `MaxValue` ####

Limit for number field. Support single number like int, float, and combo numbers like vector, color. Supported types are:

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

**Parameters**

It accepts 1~6 parameters. For each parameter:

1.  If it's a number type, use that value
2.  If it's a string, use as callback. The callback must return either a number type, or `null` for no limit
3.  If it's `null`, then no limit for this number

For each parameter:

*   `object position0=null`: limit for first number. If it's number types, limit this number field. Otherwise, limit for:
    *   `x` value for vector types, `Quaternion`, and rect types, and custom type 
    *   `r` value for color types
    *   `x` value for `Bounds.center` and `BoundsInt.position`
*   `object position1=null`: limit for:
    *   `y` value for vector types, `Quaternion`, and rect types, and custom type
    *   `g` value for color types
    *   `y` value for `Bounds.center` and `BoundsInt.position`
*   `object position2=null`: limit for:
    *   `z` value for vector types, `Quaternion`, and custom type
    *   `width` for rect types
    *   `b` value for color types
    *   `z` value for `Bounds.center` and `BoundsInt.position`
*   `object position3=null`: limit for:
    *   `w` value for vector types, `Quaternion`, and custom type
    *   `height` for rect types
    *   `a` value for color types
    *   `x` value for `Bounds.extents` and `BoundsInt.size`
*   `object position4=null`: limit for:
    *   `y` value for `Bounds.extents` and `BoundsInt.size`
*   `object position5=null`: limit for:
    *   `z` value for `Bounds.extents` and `BoundsInt.size`

Allow Multiple: Yes

```csharp
using SaintsField;

public int upLimit;

[MinValue(0), MaxValue(nameof(upLimit))] public int min0Max;
[MinValue(nameof(upLimit)), MaxValue(10)] public float fMinMax10;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/7714fa76-fc5c-4ebc-9aae-be189cef7743)](https://github.com/TylerTemp/SaintsField/assets/6391063/ea2efa8d-86e6-46ba-bd7d-23e7577f7604)

Example:

```csharp
// Color, but requires alpha=1 (no transparent)

using SaintsField;

[MinValue(position3: 255)]
[MaxValue(position3: 255)]
public Color32 color32NoAlpha;

[MinValue(position3: 1)]
[MaxValue(position3: 1)]
public Color color32Alpha;
```

Example with callback field walk:

```csharp
[MinMaxSlider(10, 20)] public Vector2Int heightRange;

[MinValue(position3: nameof(heightRange) + ".x")]
[MaxValue(position3: nameof(heightRange) + ".y")]
public Rect rectHeightLimited;
```

[![video](https://github.com/user-attachments/assets/6d6e729a-26f1-4580-a7e9-657bc9aebb21)](https://github.com/user-attachments/assets/bfb9c209-5feb-4e27-8bcb-846786ea9172)

#### `RequireType` ####

Allow you to specify the required component(s) or **interface**(s) for a field.

If the signed field does not meet the requirement, it'll:

*   show an error message, if `freeSign=false`
*   prevent the change, if `freeSign=true`

`customPicker` will allow you to pick an object which are already meet the requirement(s).

Overload:

*   `RequireTypeAttribute(bool freeSign = false, bool customPicker = true, params Type[] requiredTypes)`
*   `RequireTypeAttribute(bool freeSign, params Type[] requiredTypes)`
*   `RequireTypeAttribute(EPick editorPick, params Type[] requiredTypes)`
*   `RequireTypeAttribute(params Type[] requiredTypes)`

For each argument:

*   `bool freeSign=false`

    If true, it'll allow you to assign any object to this field, and display an error message if it does not meet the requirement(s).

    Otherwise, it will try to prevent the change.

*   `bool customPicker=true`

    Show a custom picker to pick an object. The showing objects are already meet the requirement(s).

*   `EPick editorPick=EPick.Assets | EPick.Scene`

    The picker type for the custom picker. `EPick.Assets` for assets, `EPick.Scene` for scene objects.

*   `params Type[] requiredTypes`

    The required component(s) or interface(s) for this field.

*   AllowMultiple: No

```csharp
using SaintsField;

public interface IMyInterface {}

public class MyInter1: MonoBehaviour, IMyInterface {}
public class MySubInter: MyInter1 {}

public class MyInter2: MonoBehaviour, IMyInterface {}

[RequireType(typeof(IMyInterface))] public SpriteRenderer interSr;
[RequireType(typeof(IMyInterface), typeof(SpriteRenderer))] public GameObject interfaceGo;

[RequireType(true, typeof(IMyInterface))] public SpriteRenderer srNoPickerFreeSign;
[RequireType(true, typeof(IMyInterface))] public GameObject goNoPickerFreeSign;
```

![RequireType](https://github.com/TylerTemp/SaintsField/assets/6391063/fa296163-611b-4e4a-8218-f682e464ee50)

#### `ArraySize` ####

A decorator that limit the size of the array or list.

Enable `SaintsEditor` if possible, otherwise:

1.  When the field is 0 length, it'll not be filled to target size.
2.  You can always change it to 0 size.
3.  Delete an element will first be deleted, then the array will duplicate the last element

If SaintsEditor is enabled, the add/remove button and size input will be disabled accordingly, thus avoid these issues.

Parameters:

*   `int size` the size of the array or list
*   `int min` min value of the size
*   `int max` max value of the size
*   `string groupBy = ""` for error message grouping

Parameters overload:

*   `string callback`: a callback or property for the size.

    If the value is an integer, the size is fixed to this value.

    If the value is a `(int, int)` tuple, a `Vector2`/`Vector2Int`, the size will be limited to the range. If any value in the range is `< 0`, then the side is not limited. For example, `(1, -1)` means the size is at least 1. `(-1, 20)` means the max size is 20.

    If the value is a `Vector3`/`Vector3Int`, then the `x`, `y` value will be used as the limit

    If the min `>= 0` and the max `< min`, the max value will be ignored

*   `string groupBy = ""` for error message grouping

*   Allow Multiple: Yes

For example:

*   `[ArraySize(3)]` will make the array size fixed to 3
*   `[ArraySize(1, 5)]` will make the array size range to 1-5 (both included)
*   `[ArraySize(min: 1)]` will make the array size at least 1 (no max value specific). Useful to require a non-empty array.

```csharp
using SaintsField;

[ArraySize(3)]
public string[] myArr;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/4a2f3d42-d574-4212-a57a-76328fbf218f)

```csharp
using SaintsField;
using SaintsField.Playa;

[MinValue(1), Range(1, 10)] public int intValue;
[ArraySize(nameof(intValue)), ListDrawerSettings] public string[] dynamic1;

[Space]
public Vector2Int v2Value;
[ArraySize(nameof(v2Value)), ListDrawerSettings] public string[] dynamic2;
```

[![video](https://github.com/user-attachments/assets/fdf756bc-b548-4047-a667-b15887055b2e)](https://github.com/user-attachments/assets/bc3b3387-08b7-45da-9597-1333edb31c95)

### Miscellaneous ###

#### `Dropdown` ####

A tree dropdown selector. Supports reference type, sub-menu, separator, search, and disabled select item, plus icon.

This is the recommended way to make a searchable dropdown.

**Arguments**

*   `string funcName=null` callback function. Must return a `Dropdown<T>`, a `IEnumerable<object>` (list/array etc.), a `Task<Dropdown<T>>`, a `UniTask<Dropdown<T>>`, or a `IEnumerator` that yield `Dropdown<T>` at last.
    When using on an `enum`, you can omit this parameter, and the dropdown will use the enum values as the dropdown items.
    When omitted, it will try to find all the static values from the field type.
    You can use `../` to get upward callback/property for a callback.

    When returning a task/ienumerator type, it'll wait the task then show the dropdown. Useful if your option targets needs time to load.

*   `EUnique unique=EUnique.None`: When using on a list/array, a duplicated option can be removed if `Enique.Remove`, or disabled if `EUnique.Disable`. No use for non-list/array.

*   `bool slashAsSub = true`: should it tread `/` as path seperator in dropdown? This is helpful if you have SaintsField enabled, and has `enum` defined with `InspectorName`, but the `/` does not mean for grouping

Allow Multiple: No

It can make a quick searchable dropdown:

```csharp
[Dropdown(nameof(BookDrop))] public string bookName;

private IEnumerable<string> BookDrop()
{
    return new[]
    {
        "Hackers & Painters, Vol 1",
        "Hackers & Painters, Vol 2",
        "The Art of Unix Programming, Vol 1",
        "The Art of Unix Programming, Vol 2",
        "The Mythical Man-Month, Vol 1",
        "The Mythical Man-Month, Vol 2",
    };
}
```

It can set labels for these items with rich text support

```csharp
[Dropdown(nameof(QuickDrop))] public float percent;

private Dropdown<float> QuickDrop()
{
    Dropdown<float> result = new Dropdown<float>
    {
        { "20%", 0.2f },
        { "40%", 0.4f },
        { "60%", 0.6f },
    };
    // `Add` is supported
    result.Add("80%", 0.8f);
    // rich tag is supported
    result.Add($"<color={EColor.GoldenRod}>100%<icon=lightMeter/redLight/>", 1f);
    // disable is supported
    result.Add("120%", 1.2f, true);
    return result;
}
```

![](https://github.com/user-attachments/assets/27bc0d84-a268-41d4-ad06-72bd8ba84976)

It supports nested items

```csharp
using SaintsField;

[Dropdown(nameof(AdvDropdown))] public int drops;

public Dropdown<int> AdvDropdown()
{
    return new Dropdown<int>
    {
        // a grouped value
        new Dropdown<int>("First Half")
        {
            // with icon
            new Dropdown<int>("Monday", 1, icon: "eye.png"),
            // no icon
            new Dropdown<int>("Tuesday", 2),
        },
        new Dropdown<int>("Second Half")
        {
            new Dropdown<int>("Wednesday")
            {
                new Dropdown<int>("Morning", 3, icon: "star.png"),
                new Dropdown<int>("Afternoon", 8),
            },
            new Dropdown<int>("Thursday", 4, true, icon: "star.png"),
        },
        // direct value
        new Dropdown<int>("Friday", 5, true),
        Dropdown<int>.Separator(),
        new Dropdown<int>("Saturday", 6, icon: "star.png"),
        new Dropdown<int>("Sunday", 7, icon: "star.png"),
    };
}
```

![](https://github.com/user-attachments/assets/3fe0f68c-f91a-48eb-b2dd-df23ebb08c37)

Example of up-walk

```csharp
[Serializable]
public struct Down
{
    [Dropdown("../../" + nameof(options))]  // Up walk 2 levels
    public string stringV;
}

[Serializable]
public struct MyStruct
{
    [Dropdown("../" + nameof(options))]  // Up walk 1 level
    public string stringV;
    public Down down;
}

public List<string> options;

public MyStruct myStruct;
```

![](https://github.com/user-attachments/assets/c9f42bf2-632a-496a-8ffc-74b2abbaceb9)

It supports async wait:

```csharp
using SaintsField;

// Task support
[Dropdown(nameof(BookDrop))] public string bookName;

private async Task<Dropdown<string>> BookDrop()
{
    await Task.Delay(600);

    if (showError)
    {
        throw new Exception("Some error happened here");
    }

    Dropdown<string> result = new Dropdown<string>();

    foreach (string item in new[]
             {
                 "Hackers & Painters, Vol 1",
                 "Hackers & Painters, Vol 2",
                 "The Art of Unix Programming, Vol 1",
                 "The Art of Unix Programming, Vol 2",
                 "The Mythical Man-Month, Vol 1",
                 "The Mythical Man-Month, Vol 2",
             })
    {
        result.Add(item, item);
    }

    return result;
}

// IEnumerator support
[Dropdown(nameof(IEDrop))] public int ieDrop;

private IEnumerator IEDrop()
{
    yield return new WaitForSeconds(5);
    yield return new Dropdown<int>
    {
        { "One", 1 },
        { "Two", 2 },
        { "Three", 3 },
    };
}

// UniTask support
[Dropdown(nameof(QuickDrop))] public float percent;

private async UniTask<Dropdown<float>> QuickDrop()
{
    await UniTask.Delay(600);

    Dropdown<float> result = new Dropdown<float>
    {
        { "20%", 0.2f },
        { "40%", 0.4f },
        { "60%", 0.6f },
    };
    // `Add` is supported
    result.Add("80%", 0.8f);
    // rich tag is supported
    result.Add($"<color={EColor.GoldenRod}>100%<icon=lightMeter/redLight/>", 1f);
    // disable is supported
    result.Add("120%", 1.2f, true);
    return result;
}
```

[![video](https://github.com/user-attachments/assets/3c78d9fe-aec8-4053-b671-4d78214a2fa3)](https://github.com/user-attachments/assets/9f7e5257-f7e3-4d1a-8adc-547e9836e516)

It can work with `ShowInInspector`

```csharp
using SainsField;

[ShowInInspector, Dropdown(nameof(GetItems))]
public string SelectedItem
{
    get => _selectItem;
    set => _selectItem = value;
}
```

![](https://github.com/user-attachments/assets/27813b8a-497a-4572-b58d-fb3705d16a1d)

It can work with `Button`/`ShowInInspcetor` function parameters

```csharp
using SainsField;
using SainsField.Playa;

[ShowInInspector]
[Dropdown(nameof(GetItems))]  // change the returned value display
private string SelectItemWithButton([Dropdown(nameof(GetItems))] string item)
{
    return item;
}

[Button]
[Dropdown(nameof(GetItems))]  // change the returned value display
private string SelectItemWithButton([Dropdown(nameof(GetItems))] string item)
{
    return item;
}
```

![](https://github.com/user-attachments/assets/c2534cdd-a257-4b27-9346-ea439741cdff)

#### `OptionsDropdown` / `PairsDropdown` ####

Like `Dropdown`, but allows you to quickly set some const expression value

```csharp
use SaintsField;

[OptionsDropdown(EUnique.Disable, "Hor/Left", "Hor/Right", "Vert/Top", "Vert/Bottom", "Center")]
public string[] treeOpt;
```

![](https://github.com/user-attachments/assets/443b95f6-7010-4fea-a62a-40eaed1e5c22)

```csharp
use SaintsField;

public enum Direction
{
    None,
    Left,
    Right,
    Up,
    Down,
    Center,
}

[PairsDropdown("negative/1", -1, "negative/2", 2, "negative/3", -3, "zero", 0, "positive/1", 1, "positive/2", 2, "positive/3", 3)]
public int treeIntOpt;

// useful if you don't want the entire enum
[PairsDropdown(EUnique.Disable, "Hor/<-", Direction.Left, "Hor/->", Direction.Right, "Vert/↑", Direction.Up, "Vert/↓", Direction.Down)]
public Direction[] treeDireOpt;
```

![](https://github.com/user-attachments/assets/d7aab70a-df72-4527-9cd4-16cb9e91ab9b)

![](https://github.com/user-attachments/assets/63fb22dd-5aaa-4e7a-9b0b-ac15270316f7)

#### `FlagsDropdown` ####

>   [!NOTE]
>   This is default applied to `enum`-flags if you have SaintsEditor enabled

A searchable dropdown for enum flags (bit mask). Useful when you have a big enum flags type.

Parameters:

*   `bool slashAsSub = true`: should it tread `/` as path seperator in dropdown? This is helpful if you have SaintsField enabled, and has `enum`(flags) defined with `InspectorName`, but the `/` does not mean for grouping

```csharp
using SaintsField;

[Serializable, Flags]
public enum F
{
    [InspectorName("[Null]")]  // InspectorName is optional
    Zero,
    [InspectorName("Options/Value1")]
    One = 1,
    [InspectorName("Options/Value2")]
    Two = 1 << 1,
    [InspectorName("Options/Value3")]
    Three = 1 << 2,
    Four = 1 << 3,
}

[FlagsDropdown]
public F flags;
```

![image](https://github.com/user-attachments/assets/3080d503-3bd5-4624-936a-dc5e150e0e43)

#### `AdvancedDropdown` ####

A dropdown selector. Supports reference type, sub-menu, separator, search, and disabled select item, plus icon.

**Known Issue**:

1.  IMGUI: Using Unity's [`AdvancedDropdown`](https://docs.unity3d.com/ScriptReference/IMGUI.Controls.AdvancedDropdown.html). Unity's `AdvancedDropdown` allows to click the disabled item and close the popup, thus you can still click the disable item.
    This is a BUG from Unity. I managed to "hack" it around to show again the popup when you click the disabled item, but you will see the flick of the popup.

    This issue is not fixable unless Unity fixes it.

    This bug only exists in IMGUI

2.  UI Toolkit:

    The group indicator uses `ToolbarBreadcrumbs`. Sometimes you can see text get wrapped into lines. This is because Unity's UI Toolkit has some layout issue, that it can not have the same layout even with same elements+style+boundary size.

    This issue is not fixable unless Unity fixes it. This issue might be different on different Unity (UI Toolkit) version.

**Arguments**

*   `string funcName=null` callback function. Must return either a `Dropdown<T>` or a `IEnumerable<object>` (list/array etc.).
    When using on an `enum`, you can omit this parameter, and the dropdown will use the enum values as the dropdown items.
    When omitted, it will try to find all the static values from the field type.
    You can use `../` to get upward callback/property for a callback
*   `EUnique unique=EUnique.None`: When using on a list/array, a duplicated option can be removed if `Enique.Remove`, or disabled if `EUnique.Disable`. No use for non-list/array.
*   AllowMultiple: No

**`Dropdown<T>`**

*   `string displayName` item name to display
*   `T value` or `IEnumerable<Dropdown<T>> children`: value means it's a value item. Otherwise, it's a group of items, which the values are specified by `children`
*   `bool disabled = false` if item is disabled
*   `string icon = null` the icon for the item.

    Note: setting an icon for a parent group will result a weird issue on its subpage's title and block the items. This is not fixable unless Unity decide to fix it.

*   `bool isSeparator = false` if item is a separator. You should not use this, but `Dropdown<T>.Separator()` instead

```csharp
using SaintsField;

[AdvancedDropdown(nameof(AdvDropdown)), BelowText(nameof(drops), true)] public int drops;

public Dropdown<int> AdvDropdown()
{
    return new Dropdown<int>("Days")
    {
        // a grouped value
        new Dropdown<int>("First Half")
        {
            // with icon
            new Dropdown<int>("Monday", 1, icon: "eye.png"),
            // no icon
            new Dropdown<int>("Tuesday", 2),
        },
        new Dropdown<int>("Second Half")
        {
            new Dropdown<int>("Wednesday")
            {
                new Dropdown<int>("Morning", 3, icon: "eye.png"),
                new Dropdown<int>("Afternoon", 8),
            },
            new Dropdown<int>("Thursday", 4, true, icon: "eye.png"),
        },
        // direct value
        new Dropdown<int>("Friday", 5, true),
        Dropdown<int>.Separator(),
        new Dropdown<int>("Saturday", 6, icon: "eye.png"),
        new Dropdown<int>("Sunday", 7, icon: "eye.png"),
    };
}
```

**IMGUI**

![advanced_dropdown](https://github.com/TylerTemp/SaintsField/assets/6391063/d22d56b1-39c2-4ec9-bfbb-5e61dfe1b8a2)

**UI Toolkit**

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/ad2f556b-7d98-4f49-a1ad-e2a5a52bf8f0)](https://github.com/TylerTemp/SaintsField/assets/6391063/157838e7-1f63-4b44-9503-bbb0004db7e8)

There is also a parser to automatically separate items as sub items using `/`:

```csharp
using SaintsField;

[AdvancedDropdown(nameof(AdvDropdown))] public int selectIt;

public Dropdown<int> AdvDropdown()
{
    return new Dropdown<int>("Days")
    {
        {"First Half/Monday", 1, false, "star.png"},  // enabled, with icon
        {"First Half/Tuesday", 2},

        {"Second Half/Wednesday/Morning", 3, false, "star.png"},
        {"Second Half/Wednesday/Afternoon", 4},
        {"Second Half/Thursday", 5, true, "star.png"},  // disabled, with icon
        "",  // root separator
        {"Friday", 6, true},  // disabled
        "",
        {"Weekend/Saturday", 7, false, "star.png"},
        "Weekend/",  // separator under `Weekend` group
        {"Weekend/Sunday", 8, false, "star.png"},
    };
}
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/1bbad2f3-e1aa-4175-a6b1-fd350c58feb3)

You can use this to make a searchable dropdown:

```csharp
using SaintsField;

[AdvancedDropdown(nameof(AdvDropdownNoNest))] public int searchableDropdown;

public Dropdown<int> AdvDropdownNoNest()
{
    return new Dropdown<int>("Days")
    {
        {"Monday", 1},
        {"Tuesday", 2, true},  // disabled
        {"Wednesday", 3, false, "star.png"},  // enabled with icon
        {"Thursday", 4, true, "star.png"},  // disabled with icon
        {"Friday", 5},
        "",  // separator
        {"Saturday", 6},
        {"Sunday", 7},
    };
}
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/1e0ad6f4-e65d-4953-9f2a-fa9e22e706af)

Example of returning an array/list:

```csharp
// field:
[AdvancedDropdown(nameof(childTrans))] public Transform selected;
[GetComponentInChildren] public Transform[] childTrans;

// or a callback of IEnumerable:
[AdvancedDropdown(nameof(ChildTrans))] public Transform selectedCallback;
private IEnumerable<Transform> ChildTrans() => transform.Cast<Transform>();
```

![image](https://github.com/user-attachments/assets/f6ff44c4-64eb-43f6-b12b-d2121aef095c)

Finally, using it on an `enum` to select one `enum` without needing to specify the callback function.

If you add `InspectorName` to the `enum`, the item name will be changed to the `InspectorName` content.

```csharp
[Serializable]
public enum MyEnum
{
    [InspectorName("1")]  // InspectorName is optional. Just for you to have more fancy control
    First,
    [InspectorName("2")]
    Second,
    [InspectorName("3")]
    Third,
    [InspectorName("4/0")]
    ForthZero,
    [InspectorName("4/1")]
    ForthOne,
}

[AdvancedDropdown] public MyEnum myEnumAdvancedDropdown;
```

![image](https://github.com/user-attachments/assets/ebc2e2f7-3534-4ff7-8710-29a990f5dea4)

Also, using on a type like `Color` to pick a pre-defined static value:

```csharp
[AdvancedDropdown] public Color builtInColor;
[AdvancedDropdown] public Vector2 builtInV2;
[AdvancedDropdown] public Vector3Int builtInV3Int;
```

![image](https://github.com/user-attachments/assets/404d4cd6-b4bf-4521-b633-2dd745ec4de1)

Example of up-walk

```csharp
[Serializable]
public struct Down
{
    [AdvancedDropdown("../../" + nameof(options))]  // Up walk 2 levels
    public string stringV;
}

[Serializable]
public struct MyStruct
{
    [AdvancedDropdown("../" + nameof(options))]  // Up walk 1 level
    public string stringV;
    public Down down;
}

public List<string> options;

public MyStruct myStruct;
```

![](https://github.com/user-attachments/assets/c9f42bf2-632a-496a-8ffc-74b2abbaceb9)

#### `AdvancedOptionsDropdown` / `AdvancedPairsDropdown` ####

Like `AdvancedDropdown`, but allows you to quickly set some const expression value

Useful when you don't want the entire enum

```csharp
use SaintsField;

[AdvancedOptionsDropdown(0.5f, 1f, 1.5f, 2f, 2.5f, 3f)]
public float floatOpt;

[AdvancedOptionsDropdown(EUnique.Disable, "Left", "Right", "Top", "Bottom", "Center")]
public string[] stringOpt;
```

![](https://github.com/user-attachments/assets/a26d89c6-5be7-4d66-8782-a927585b01dd)

```csharp
use SaintsField;

[AdvancedPairsDropdown("negative/1", -1, "negative/2", 2, "negative/3", -3, "zero", 0, "positive/1", 1, "positive/2", 2, "positive/3", 3)]
public int intOpt;

public enum Direction
{
    None,
    Left,
    Right,
    Up,
    Down,
    Center,
}

// useful if you don't want the entire enum
[AdvancedPairsDropdown(EUnique.Disable, "<-", Direction.Left, "->", Direction.Right, "↑", Direction.Up, "↓", Direction.Down)]
public Direction[] direOpt;
```

![](https://github.com/user-attachments/assets/01501513-d00d-4320-94e9-6c76a81a3c2a)

#### `MenuDropdown` ####

A dropdown selector. Supports reference type, sub-menu, separator, and disabled select item.

If you want a searchable dropdown, see `AdvancedDropdown`.

*   `string funcName=null` callback function. Must return a `MenuDropdown<T>`.
    When using on an `enum`, you can omit this parameter, and the dropdown will use the enum values as the dropdown items.
*   `bool slashAsSub=true` treat `/` as a sub item.

    Note: In `IMGUI`, this just replace `/` to Unicode [`\u2215` Division Slash ∕](https://www.compart.com/en/unicode/U+2215), and WILL have a little bit of overlap with nearby characters.

*   `EUnique unique=EUnique.None`: When using on a list/array, a duplicated option can be removed if `Enique.Remove`, or disabled if `EUnique.Disable`. No use for non-list/array.
*   AllowMultiple: No

If you're using UI Toolkit, the search box can also search the path too (rather than just the value).

**Example**

```csharp
using SaintsField;

[MenuDropdown(nameof(GetDropdownItems))] public float _float;

public GameObject _go1;
public GameObject _go2;
[MenuDropdown(nameof(GetDropdownRefs))] public GameObject _refs;

private MenuDropdown<float> GetDropdownItems()
{
    return new MenuDropdown<float>
    {
        { "1", 1.0f },
        { "2", 2.0f },
        { "3/1", 3.1f },
        { "3/2", 3.2f },
    };
}

private MenuDropdown<GameObject> GetDropdownRefs => new MenuDropdown<GameObject>
{
    {_go1.name, _go1},
    {_go2.name, _go2},
    {"NULL", null},
};
```

![dropdown](https://github.com/TylerTemp/SaintsField/assets/6391063/aa0da4aa-dfe1-4c41-8d70-e49cc674bd42)

To control the separator and disabled item

```csharp
using SaintsField;

[MenuDropdown(nameof(GetDropdownItems))]
public Color color;

private MenuDropdown<Color> GetDropdownItems()
{
    return new MenuDropdown<Color>
    {
        { "Black", Color.black },
        { "White", Color.white },
        MenuDropdown<Color>.Separator(),
        { "Basic/Red", Color.red, true },  // the third arg means it's disabled
        { "Basic/Green", Color.green },
        { "Basic/Blue", Color.blue },
        MenuDropdown<Color>.Separator("Basic/"),
        { "Basic/Magenta", Color.magenta },
        { "Basic/Cyan", Color.cyan },
    };
}
```

And you can always manually add it:

```csharp
MenuDropdown<Color> dropdownList = new MenuDropdown<Color>();
dropdownList.Add("Black", Color.black);  // add an item
dropdownList.Add("White", Color.white, true);  // and a disabled item
dropdownList.AddSeparator();  // add a separator
```

![color](https://github.com/TylerTemp/SaintsField/assets/6391063/d7f8c9c1-ba43-4c2d-b53c-f6b0788202e6)

The look in the UI Toolkit with `slashAsSub: false`:

![dropdown_ui_toolkit](https://github.com/TylerTemp/SaintsField/assets/6391063/e6788204-ff04-4096-a37a-26d68e852737)

Finally, using it on an `enum` to select one `enum` without needing to specify the callback function.

If you add `InspectorName` to the `enum`, the item name will be changed to the `InspectorName` content.

```csharp
[Serializable]
public enum MyEnum
{
    [InspectorName("1")]  // InspectorName is optional. Just for you to have more fancy control
    First,
    [InspectorName("2")]
    Second,
    [InspectorName("3")]
    Third,
    [InspectorName("4/0")]
    ForthZero,
    [InspectorName("4/1")]
    ForthOne,
}

[MenuDropdown] public MyEnum myEnumDropdown;
```

![image](https://github.com/user-attachments/assets/46ddc541-8773-4571-9aeb-f3fe25c5f783)

#### `CustomContextMenu` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Add a context menu (right click) item for a target

**Parameters**:
*   `string funcName null`: which function should it call when selected. If `null`, add an seperator instead.
*   `string menuName = null`: menu item name.

    If `null`, use "funcName" as name.

    If starts with `$`, use a callback instead. Callback can must be one of:

    ```csharp
    string MyMenuName(MyFieldType fieldValue);
    string MyMenuName();
    (string menuName, EContextMenuStatus menuStatus)  MyMenuName(MyFieldType fieldValue);
    (string menuName, EContextMenuStatus menuStatus)  MyMenuName();
    ```

`EContextMenuStatus` can be:

*   `Normal`
*   `Checked`
*   `Disabled`

Allow Multiple: Yes

Simple Example:

```csharp
using SaintsField;

[CustomContextMenu(nameof(MyCallback))]  // use default name
[CustomContextMenu(nameof(Func1), "Custom/Debug")]  // use sub item
[CustomContextMenu(nameof(Func2), "Custom/Set")]  // use sub item
public string content;

private void MyCallback()
{
    Debug.Log("clicked on MyCallback");
}
private void Func1(string c)  // you can accept the current field's value
{
    Debug.Log(c);
}
private void Func2()
{
    content = "Hi There";
}
```

![](https://github.com/user-attachments/assets/fc1e5a0d-0848-4007-930c-ed09f3e07981)

Dynamic item control:

```csharp
using SaintsField;

[CustomContextMenu(":Debug.Log", "$" + nameof(DynamicMenuCallback))]  // use `:` for static method calling
[CustomContextMenu(nameof(DynamicMenuInfoClick), "$" + nameof(DynamicMenuInfo))]
public string content;

public string DynamicMenuCallback()  // dynamic control the item name;
{
    return $"Random {Random.Range(0, 9)}";
}

public bool hasContextMenu;
public bool isChecked;
public bool isDisabled;

private void DynamicMenuInfoClick()
{
    isChecked = !isChecked;
}

public (string menuName, EContextMenuStatus menuStatus) DynamicMenuInfo()  // control it's label & status
{
    if (!hasContextMenu)
    {
        return (null, default);
    }
    EContextMenuStatus status = EContextMenuStatus.Normal;
    if (isChecked)
    {
        status = EContextMenuStatus.Checked;
    }
    else if (isDisabled)
    {
        status = EContextMenuStatus.Disabled;
    }
    return ($"My Menu {status}", status);
}
```

[![video](https://github.com/user-attachments/assets/90b771b9-2656-45aa-af77-ebd0e5a82ad8)](https://github.com/user-attachments/assets/78ad620f-9bf9-4096-b866-9241f535ac9f)

`IEnumerator` callback is supported:

```csharp
using SaintsField;

[CustomContextMenu(nameof(MyGenerator))] // use default name
public int myInt;

private IEnumerator MyGenerator()
{
    for (int i = 0; i < 100; i++)
    {
        Debug.Log(i);
        myInt = i;
        yield return null;
    }
}
```

[![video](https://github.com/user-attachments/assets/2a7e998c-9734-4025-94c5-38bc64cd89f4)](https://github.com/user-attachments/assets/0ad83278-3069-45ea-af32-102d7f34c463)

This attribute works with `ShowInInspector`

```csharp
using SaintsField;

[CustomContextMenu("$" + nameof(ResetIntV))]
[ShowInInspector] private int _intV;

private void ResetIntV()
{
    _intV = 0;
}
```

![](https://github.com/user-attachments/assets/c7dedce1-c5aa-4467-ad81-a730c1028bd4)

Using on a function, it'll add context to the whole component target inspector

```csharp
using SaintsField;

[CustomContextMenu]  // The whole component will have this context menu
private void Wizard()
{
}
```

![](https://github.com/user-attachments/assets/01472cef-3abf-4af0-8cb6-764a792fcc1b)

Using on a function of a general struct/class, it'll add context to the drawer of this struct/class

```csharp
using SaintsField;

[Serializable]
public struct MyStruct
{
    public string myString;

    [CustomContextMenu("Set My String")]  // The whole `MyStruct` type will have this context menu
    public void SetString()
    {
        myString = "My Struct Value";
    }
}

public MyStruct myStructWithContextMenu;
```

![](https://github.com/user-attachments/assets/625841b8-c5ff-4eeb-b135-0453eee2a326)

#### `FieldCustomContextMenu` ####

Add a context menu (right click) item for a target. Same as `CustomContextMenu` except:

1.  When used on an array/list, it will work on every element of the array/list, instead of the array/list itself
2.  When used on an array/list, the callback can optionaly addionally receive a index parameter
3.  Does not require `SaintsEditor`
4.  Only works on serializable field

```csharp
using SaintsField;

[FieldCustomContextMenu(nameof(Func1), "Custom/Debug")]  // use like a CustomContextMenu
public int myInt;

[FieldCustomContextMenu(nameof(ClickItemRemover), "$" + nameof(ClickItemRemoverLabel))]
public List<string> lis;

private void ClickItemRemover(object _, int index)
{
    lis.RemoveAt(index);
}

private string ClickItemRemoverLabel(string value, int index) => $"Delete {index}({value})";
```

![](https://github.com/user-attachments/assets/3e1bfa96-c3ad-4daa-9903-49f10d1e427e)

#### `ValueButtons` ####

Like tree dropdown, but this will list all options as buttons

Parameters:

*   `string funcName=null` callback function. Must return a `Dropdown<T>`, a `IEnumerable<object>` (list/array etc.), a `Task<Dropdown<T>>`, a `UniTask<Dropdown<T>>`, or a `IEnumerator` that yield `Dropdown<T>` at last.

    When using on an `enum`, you can omit this parameter, and the dropdown will use the enum values as the dropdown items.

    When using on a `bool`, you can omit thiss parameter, and a `True`, a `False` button will show.

    When returning a task/ienumerator type, it'll wait the task then show the buttons.

*   `EUnique unique=EUnique.None`: When using on a list/array, a duplicated option can be removed if `Enique.Remove`, or disabled if `EUnique.Disable`. No use for non-list/array.
*   `bool noFold=false`: when `True`, always expand the buttons
*   `EObsolete obsolete=EObsolete.Remove`: when using on an enum, controls how values marked with `[Obsolete]` are displayed:
    *   `EObsolete.Remove`: hide obsolete values
    *   `EObsolete.Disable`: show obsolete values as disabled buttons
    *   `EObsolete.Include`: show obsolete values as selectable buttons
*   Allow Multiple: No

Use property/field/function as options

```csharp
using SaintsField;

public List<string> stringItems;
[ValueButtons(nameof(stringItems))] public string clickAButton;

[GetComponentInChildren] public Transform[] transOpts;
[ValueButtons(nameof(transOpts))] public Transform transformSelect;  // This will use the object's `.ToString()` as button label

// Use a function (list, array, etc.)
private IEnumerable<Transform> GetTransOpts() => transOpts; // list, array, anything that is IEnumerable
[ValueButtons(nameof(GetTransOpts))] public Transform transformCallback;
```

![](https://github.com/user-attachments/assets/33fc3acb-5511-4b93-a472-239bebb105b4)

You can also control the enable/disable using callback

```csharp
using SaintsField;

// Use OptionList for a bit more control
private OptionList<Transform> GetTransAdvanced()
{
    OptionList<Transform> result = new OptionList<Transform>
    {
        {transOpts[0].name, transOpts[0]},  // inline add
    };

    // direct add
    result.Add(transOpts[1].name, transOpts[1], true);  // true means disabled
    // rich tags are supported
    result.Add($"<color={EColor.Aquamarine}><icon=star.png/> {transOpts[1].name}", transOpts[2]);
    result.Add(transOpts[3].name, transOpts[3]);
    return result;
}
[ValueButtons(nameof(GetTransAdvanced))] public Transform transformAdvanced;
```

![](https://github.com/user-attachments/assets/e8679a49-3899-4797-bf58-5f51c44bb699)

Using on an `enum` to pick one value

Note: this does not allow bitwise/flags select. It only select one value. For `Flags`, please check `EnumToggleButtons`

```csharp
using SaintsField;

// Use on enum
[Serializable]
public enum EnumOpt
{
    First,
    Second,
    Third,
    [InspectorName("<color=lime><label/>")]  // change name is supported
    Forth,
}
[ValueButtons] public EnumOpt myEnum;
```

![](https://github.com/user-attachments/assets/83eefee7-5d0a-4c88-84d7-95a97c56f860)

Obsolete enum values are removed by default. Use `EObsolete.Disable` or `EObsolete.Include` to keep them visible:

```csharp
[Serializable]
public enum EnumWithObsolete
{
    Default,
    [Obsolete("Use Default instead")]
    Legacy,
}

[ValueButtons] public EnumWithObsolete withoutObsolete;
[ValueButtons(EObsolete.Disable)] public EnumWithObsolete disabledObsolete;
[ValueButtons(EObsolete.Include)] public EnumWithObsolete includedObsolete;
```

![](https://github.com/user-attachments/assets/dc8c8fe5-49c4-4a9e-b59f-8317e617fab6)

Using on a bool to toggle `True`/`False`

```csharp
using SaintsField;

// Use on bool
[ValueButtons] public bool myBool;
```

![](https://github.com/user-attachments/assets/b89c8137-f967-4a1b-8e90-4d449801c3e9)

Using on a type without callback to get all the static/const values

```csharp
using SaintsField;

// Use to get const/static from type
[ValueButtons] public Color unityColors;
```

![](https://github.com/user-attachments/assets/4b76bb2b-f2fd-4efb-a879-71eef57c7444)

If your target need some time to load, Task<Dropdown<T>>/UniTask<Dropdown<T>>/ienumerator is supported:

```csharp
using SaintsField;

[ValueButtons(nameof(GetTransAdvanced), noFold: true)] public int transformAdvanced;

private async Task<Dropdown<int>> GetTransAdvanced()
{
    await Task.Delay(500);

    Dropdown<int> list = new Dropdown<int>();
    for (int number = 0; number < 10; number++)
    {
        list.Add($"{number}", number);
    }

    return list;  // for ienumerator, use `yield return Dropdown<T>` here;
}
```

It'll show nothing until the task/ienumerator is finished

This can works with `ShowInInspector`

```csharp
[ShowInInspector, ValueButtons(nameof(stringItems))]
public string ShowClickAButton
{
    get => clickAButton;
    set => clickAButton = value;
}
```

It works with `ShowInInspector`/`Button` parameters & return value

```csharp
[ShowInInspector]
[ValueButtons(nameof(ValueButtonsResultProvider))]
private int ShowValueButton([ValueButtons(nameof(ValueButtonsOptionProvider))] int opt) => opt;

[Button]
[ValueButtons(nameof(ValueButtonsResultProvider))]
private int ShowValueButton([ValueButtons(nameof(ValueButtonsOptionProvider))] int opt) => opt;

private Dropdown<int> ValueButtonsOptionProvider() => new Dropdown<int>
{
    { "<icon=lightMeter/greenLight/>", 2 },
    { "<icon=lightMeter/redLight/>", 4 },
};

private Dropdown<int> ValueButtonsResultProvider() => new Dropdown<int>
{
    { "<icon=toggle on focus@2x/>", 2 },
    { "<icon=toggle focus@2x/>", 4 },
};
```

![](https://github.com/user-attachments/assets/1f3b2546-d6f6-4dda-b20a-19641c2bcfb6)

#### `OptionsValueButtons` / `PairsValueButtons` ####

Select an option directly in the attribute.

```csharp
[OptionsValueButtons(0.5f, 1f, 1.5f, 2f, 2.5f, 3f)]
public float floatOpt;
```

![](https://github.com/user-attachments/assets/b9eb7bab-cac4-42f0-bb0b-ba281b398008)

Or add labels for these values

```csharp
[PairsValueButtons(
        "<icon=d_scrollleft/>", Direction.Left,
        "<icon=d_scrollup/>", Direction.Up,
        "<icon=d_scrollright/>", Direction.Right,
        "<icon=d_scrolldown/>", Direction.Down
    )]
public Direction direct;

[PairsValueButtons(
    "<color=brown>Broken", 0,
    "<color=green>Normal", 1,
    "<color=blue>Rare", 2,
    "<color=yellow>Legend", 3
)]
public int quality;
```

![](https://github.com/user-attachments/assets/cefb9072-badc-4105-9455-ba8891b42235)

#### `EnumToggleButtons` ####

A toggle buttons group for enum flags (bit mask) or a normal enum. It provides a button to toggle all bits on/off for flags, or a quick selector for normal enum.

This field has compact mode and expanded mode.

Note: Use `DefaultExpand` if you want it to be expanded by default.

(Old Name: `EnumFlags`)

**Parameters**:

*   `bool noFold=false`: when `True`, always expand the buttons
*   `EObsolete obsolete=EObsolete.Remove`: controls how values marked with `[Obsolete]` are displayed:
    *   `EObsolete.Remove`: hide obsolete values
    *   `EObsolete.Disable`: show obsolete values as disabled buttons
    *   `EObsolete.Include`: show obsolete values as selectable buttons

```csharp
using SaintsField;

[Serializable, Flags]
public enum BitMask
{
    None = 0,  // this will be hide as we will have an all/none button
    Mask1 = 1,
    Mask2 = 1 << 1,
    Mask3 = 1 << 2,
}

[EnumToggleButtons] public BitMask myMask;
```

[![video](https://github.com/user-attachments/assets/13f86449-6632-4489-ba3f-31e55f718966)](https://github.com/user-attachments/assets/11610852-fd14-41f0-b74e-a2c83dc8860e)

For a normal enum it allows you to do a quick select

```csharp
[Serializable]
public enum EnumNormal  // normal enum, not flags
{
    First,
    Second,
    [InspectorName("<color=lime><label /></color>")]
    Third,
}

[EnumToggleButtons] public EnumNormal myEnumNormal;

[Serializable]
public enum EnumWithObsolete
{
    Default,
    [Obsolete("Use Default instead")]
    Legacy,
}

[EnumToggleButtons] public EnumWithObsolete withoutObsolete;
[EnumToggleButtons(EObsolete.Disable)] public EnumWithObsolete disabledObsolete;
[EnumToggleButtons(EObsolete.Include)] public EnumWithObsolete includedObsolete;

[Serializable]
public enum EnumExpand
{
    Value1,
    Value2,
    Value3,
    Value4,
    Value5,
    Value6,
    Value7,
    Value8,
    Value9,
    Value10,
}
// expand it by default
[EnumToggleButtons, DefaultExpand] public EnumExpand enumExpand;
```

![image](https://github.com/user-attachments/assets/4e839b76-7228-48bd-ae4f-388a79d2534a)

Obsoleted type will have a different style if included

![](https://github.com/user-attachments/assets/eb2b5675-ea5d-4157-9db3-5b357bd5e122)

You can use `InspectorName` to change the name of the buttons.

```csharp
[Serializable, Flags]
public enum BitMask
{
    None = 0,  // this will be replaced for all/none button
    [InspectorName("M<color=red>1</color>")]
    Mask1 = 1,
    [InspectorName("M<color=green>2</color>")]
    Mask2 = 1 << 1,
    [InspectorName("M<color=blue>3</color>")]
    Mask3 = 1 << 2,
    [InspectorName("M4")]
    Mask4 = 1 << 3,
    Mask5 = 1 << 4,
}

[EnumToggleButtons]
public BitMask myMask;
```

![image](https://github.com/user-attachments/assets/a61d9613-8c18-456f-9f27-e25193722dfb)

#### `ResizableTextArea` ####

This `TextArea` will always grow its height to fit the content. (minimal height is 3 rows).

Note: Unlike NaughtyAttributes, this does not have a text-wrap issue.

Parameters:

*   `bool inline=false`: true to use a normal field style that the label & input in the same line
*   `int minRow=0`: >1 to set the minimal row height  

Allow Multiple: No

Example style: 

```csharp
using SaintsField;

[ResizableTextArea] public string defaultStyle;
[ResizableTextArea(inline: true)] public string inlineStyle;
[ResizableTextArea(minRow: 3)] public string default3;
[ResizableTextArea(inline: true, minRow: 3)] public string inline3;
```

![](https://github.com/user-attachments/assets/7e3d4791-6daf-4725-aebb-8cc9e3bffce9)

```csharp
using SaintsField;

[SerializeField, ResizableTextArea] private string _short;
[SerializeField, ResizableTextArea] private string _long;
[SerializeField, LabelText(null), ResizableTextArea] private string _noLabel;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/202a742a-965c-4e68-a829-4a8aa4c8fe9e)](https://github.com/TylerTemp/SaintsField/assets/6391063/64ad9c16-19e2-482d-9186-60d42fb34922)

It works with `ShowInInspector`

```csharp
[ShowInInspector, ResizableTextArea]
public string RawTa
{
    get => ta;
    set => ta = value;
}
```

![](https://github.com/user-attachments/assets/3d7ab248-b705-48d1-b324-0d8e77b85bc5)

It can work with `ShowInInspector`

```csharp
[ShowInInspector, ResizableTextArea]
private string TextArea
{
    get => _textArea;
    set => _textArea = value;
}
```

![](https://github.com/user-attachments/assets/e5796fbb-8e58-49e2-9142-d22291b1c3d1)

It can work with `ShowInInspector`/`Button` parameters and return value

```csharp
[Button, ResizableTextArea]
private string TestTextAreaBtn([ResizableTextArea] string text)
{
    return "Button: " + text;
}

[ShowInInspector, ResizableTextArea]
private string TestTextAreaShowInInspector([ResizableTextArea] string text)
{
    return "ShowInInspector: " + text;
}
```

![](https://github.com/user-attachments/assets/36b8312e-de32-4964-acda-3a027c80c086)

#### `LeftToggle` ####

A toggle button on the left of the bool field. Only works on boolean field.

```csharp
using SaintsField;

[LeftToggle] public bool myToggle;
[LeftToggle, LabelText("<color=green><label />")] public bool richToggle;
```

![left_toggle](https://github.com/TylerTemp/SaintsField/assets/6391063/bb3de042-bfd8-4fb7-b8d6-7f0db070a761)

This works with `ShowInInspector`/`Button` and their parameters

#### `PrefixToggle` ####

Put a toggle in front of the field

**Parameters**:

*   `string name`: toggle target. Either be the name of the serializable bool field, or a field/property of a non-serializable bool  
*   `string showIf=""`: a callback/field/property to control if this prefix toggle need to show

Allow Multiple: Yes

```csharp
using SaintsField;

// Example: put a bool field as a prefix of another field
// hide the toggle field itself
[HideIf(true)] public bool myBool;
// prefix it
[PrefixToggle(nameof(myBool))] public int myValue;

// Example: use a non-serialized field/property as a toggle prefix
// this is a not serialized field
private bool _nonSerBool;
[PrefixToggle(nameof(_nonSerBool))] public GameObject myG;
```

![](https://github.com/user-attachments/assets/a29eedae-eb9d-49eb-a51d-1af2b956b850)

Control field disable:

```csharp
using SaintsField;

// Example: useful with `InputEnableIf`, `InputDisableIf` to control field edit
[HideIf(true)] public bool useHp;
// only allow to edit if it's checked
[PrefixToggle(nameof(useHp)), InputEnableIf(nameof(useHp)), Range(0, 100)] public int hpValue;
```

[![video](https://github.com/user-attachments/assets/773fb404-8a9a-4f7f-b89a-c39e30564426)](https://github.com/user-attachments/assets/40b23e99-9752-4244-8125-23cbd11edf43)

Control show/hide:

```csharp
 using SaintsField;

// Example: you can use `ShowIf` to control if you want the toggle show/hide
[Range(-10, 10)] public int range;
public bool ShowIfPositive() => range > 0;

[HideIf(true)] public bool overrideIfPositive;
[PrefixToggle(nameof(overrideIfPositive), showIf: nameof(ShowIfPositive))] public int v;
```

[![video](https://github.com/user-attachments/assets/046cbfde-0b26-40b3-91f3-788e9f8484ac)](https://github.com/user-attachments/assets/638c2266-5423-4359-afbb-dcf74f8570aa)

Mimic toggle group:

```csharp
// Example: you can use it to mimic a toggle group
[HideIf(true), OnValueChanged(nameof(ChangedA))] public bool optionA = true;
[PrefixToggle(nameof(optionA)), InputEnableIf(nameof(optionA))] public int valueA;
[HideIf(true), OnValueChanged(nameof(ChangedB))] public bool optionB;
[PrefixToggle(nameof(optionB)), InputEnableIf(nameof(optionB))] public GameObject valueB;
[HideIf(true), OnValueChanged(nameof(ChangedC))] public bool optionC;
[PrefixToggle(nameof(optionC)), InputEnableIf(nameof(optionC))] public Color valueC;

private void ChangedA(bool on)
{
    if(on)
    {
        optionB = optionC = false;
    }
}

private void ChangedB(bool on)
{
    if(on)
    {
        optionA = optionC = false;
    }
}

private void ChangedC(bool on)
{
    if(on)
    {
        optionA = optionB = false;
    }
}
```

[![video](https://github.com/user-attachments/assets/0f53a95e-c329-4e80-a492-23d4f14f8197)](https://github.com/user-attachments/assets/368d65ad-f5f4-4065-a5b1-24dbd68734f2)

#### `ResourcePath` ####

A tool to pick a resource path (a string) with:
1.  required types or interfaces
2.  display a type instead of showing a string
3.  pick a suitable object using a custom picker

Parameters:

*   `EStr eStr = EStr.Resource`: which kind of string value you expected:
    *  `Resource`: a resource path
    *  `AssetDatabase`: an asset path. You should NOT use this unless you know what you are doing.
    *  `Guid`: the GUID of the target object. You should NOT use this unless you know what you are doing.
*   `bool freeSign=false`:

    `true` to allow to assign any object, and gives a message if the signed value does not match.

    `false` to only allow to assign matched object, and trying to prevent the change if it's illegal.

*   `bool customPicker=true`: use a custom object pick that only display objects which meet the requirements
*   `Type compType`: the type of the component. It can be a component, or an object like `GameObject`, `Sprite`. The field will be this type. It can NOT be an interface
*   `params Type[] requiredTypes`: a list of required components or interfaces you want. Only objects with all the types can be signed.
*   AllowMultiple: No

**Known Issue**: IMGUI, manually assign a null object by using Unity's default pick will assign an empty string instead of null. Use custom pick to avoid this inconsistency.

```csharp
using SaintsField;

// resource: display as a MonoScript, requires a BoxCollider
[ResourcePath(typeof(Dummy), typeof(BoxCollider))]
[InfoBox(nameof(myResource), true)]
public string myResource;

// AssetDatabase path
[Space]
[ResourcePath(EStr.AssetDatabase, typeof(Dummy), typeof(BoxCollider))]
[InfoBox(nameof(myAssetPath), true)]
public string myAssetPath;

// GUID
[Space]
[ResourcePath(EStr.Guid, typeof(Dummy), typeof(BoxCollider))]
[InfoBox(nameof(myGuid), true)]
public string myGuid;

// prefab resource
[ResourcePath(typeof(GameObject))]
[InfoBox(nameof(resourceNoRequire), true)]
public string resourceNoRequire;

// requires to have a Dummy script attached, and has interface IMyInterface
[ResourcePath(typeof(Dummy), typeof(IMyInterface))]
[InfoBox(nameof(myInterface), true)]
public string myInterface;
```

![resource_path](https://github.com/TylerTemp/SaintsField/assets/6391063/35d683bf-7d19-4854-bdf6-ee63532fed80)

#### `ResourcesFolder` ####

A folder picker to pick a resource folder under any `Resources`. It'll give error if the selected folder is not a resource.

Parameters:

*   `string folder=""` default folder to open. If it's an empty string, it'll first try the current value of the field, then the first `Resources` folder found.
*   `string title="Choose a folder inside resources"` title of the picker
*   `string groupBy = ""` See the `GroupBy` section

```csharp
using SaintsField;

[ResourcesFolder] public string resourcesFolder;
[ResourcesFolder] public string[] resourcesFolders;
```

[![video](https://github.com/user-attachments/assets/ad5042db-6de3-4f98-8c5d-6387178e3dec)](https://github.com/user-attachments/assets/3c391078-8fcf-4dba-954d-28b6db21b57b)

#### `FieldDefaultExpand` ####

Expand every element inside an array/list. Works on normal field too.

```csharp
using SaintsField;

[Serializable]
public struct SaintsRowStruct
{
    [LayoutStart("Hi", ELayout.TitleBox)]
    public string s1;
    public string s2;

}

[FieldDefaultExpand]
public SaintsRowStruct[] expandEveryElement;

[FieldDefaultExpand]
public SaintsRowStruct defaultStruct;

[FieldDefaultExpand, SaintsRow] public SaintsRowStruct row;

[FieldDefaultExpand, GetScriptableObject, Expandable] public Scriptable so;

[Serializable, Flags]
public enum BitMask
{
    None = 0,  // this will be replaced for all/none button
    [InspectorName("M<color=red>1</color>")]
    Mask1 = 1,
    [InspectorName("M<color=green>2</color>")]
    Mask2 = 1 << 1,
    [InspectorName("M<color=blue>3</color>")]
    Mask3 = 1 << 2,
    [InspectorName("M4")]
    Mask4 = 1 << 3,
    Mask5 = 1 << 4,
}

[FieldDefaultExpand, EnumFlags] public BitMask mask;
```

#### `DefaultExpand` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Expand the field by default.

```csharp
using SaintsField;

[DefaultExpand]
public string[] arrayDefault;

[DefaultExpand]
public List<string> listDefault;

[DefaultExpand, ListDrawerSettings]
public string[] arrayDrawer;

[Serializable]
public struct TableStruct
{
    public string name;
    public int value;
}

[DefaultExpand] public TableStruct structField;

[DefaultExpand, Table] public TableStruct[] table;
```

#### `AssetsFolder` ####

A folder picker to pick a folder under `Assets`. It'll give error if the selected folder is outside of `Assets`.

Parameters:

*   `string folder="Assets"` default folder to open.
*   `string title="Choose a folder inside assets"` title of the picker
*   `string groupBy = ""` See the `GroupBy` section

```csharp
using SaintsField;

[AssetsFolder] public string assetsFolder;
[AssetsFolder] public string[] assetsFolders;
```

[![video](https://github.com/user-attachments/assets/bb11f6b5-5940-4057-9c5a-e3877ab41b54)](https://github.com/user-attachments/assets/322c6dbb-6fb7-4887-90ad-22aaf3905152)

#### `AssetPreview` ####

Show an image preview for prefabs, Sprite, Texture2D, Addressable `AssetReference`, etc. (Internally use `AssetPreview.GetAssetPreview`), or on  type.

Note: Recommended to use `AboveImage`/`BelowImage` for image/sprite/texture2D.

*   `int width=-1`

    preview width, -1 for original image size that returned by Unity. If it's greater than current view width, it'll be scaled down to fit the view. Use `int.MaxValue` to always fit the view width.

*   `int height=-1`

    preview height, -1 for auto resize (with the same aspect) using the width

*   `EAlign align=EAlign.FieldStart`

    Align of the preview image. Options are `Start`, `End`, `Center`, `FieldStart`

*   `bool above=false`

    if true, render above the field instead of below

*   `string groupBy=""`

    See the `GroupBy` section

*   Allow Multiple: No

```csharp
using SaintsField;

[AssetPreview(20, 100)] public Texture2D _texture2D;
[AssetPreview(50)] public GameObject _go;
[AssetPreview(above: true)] public Sprite _sprite;
```

![asset_preview](https://github.com/TylerTemp/SaintsField/assets/6391063/ffed3715-f531-43d0-b4c3-98d20d419b3e)

If the target is a 3D model, materal etc, the previwe panel is interactive

```csharp
using SaintsField;

[AssetPreview] public GameObject prefabWithModel;
[AssetPreview] public GameObject fbx;
[AssetPreview] public Material drawMaterial;
```

[![video](https://github.com/user-attachments/assets/bcfcac8c-c440-4ef6-86fd-27b6a85a95a5)](https://github.com/user-attachments/assets/dcbf69d7-dda8-484e-9548-d913d56d1a93)

#### `AboveImage`/`BelowImage` ####

Show an image above/below the field.

*   `string image = null`

    An image to display. This can be a property or a callback, which returns a `Sprite`, `Texture2D`, `SpriteRenderer`, `UI.Image`, `UI.RawImage`, `UI.Button`, or Addressable `AssetReference` type.

    If it's null, it'll try to get the image from the field itself.

    You can use path to specify a hierarchy target. See the example below.

*   `string maxWidth=-1`

    preview max width, -1 for original image size. If it's greater than current view width, it'll be scaled down to fit the view. . Use `int.MaxValue` to always fit the view width.

*   `int maxHeight=-1`

    preview max height, -1 for auto resize (with the same aspect) using the width

*   `EAlign align=EAlign.Start`

    Align of the preview image. Options are `Start`, `End`, `Center`, `FieldStart`

*   `string groupBy=""`

    See the `GroupBy` section

*   AllowMultiple: No

```csharp
using SaintsField;

[AboveImage(nameof(spriteField))]
// size and group
[BelowImage(nameof(spriteField), maxWidth: 25, groupBy: "Below1")]
[BelowImage(nameof(spriteField), maxHeight: 20, align: EAlign.End, groupBy: "Below1")]
public Sprite spriteField;

// align
[BelowImage(nameof(spriteField), maxWidth: 20, align: EAlign.FieldStart)]
[BelowImage(nameof(spriteField), maxWidth: 20, align: EAlign.Start)]
[BelowImage(nameof(spriteField), maxWidth: 20, align: EAlign.Center)]
[BelowImage(nameof(spriteField), maxWidth: 20, align: EAlign.End)]
public string alignField;
```

![show_image](https://github.com/TylerTemp/SaintsField/assets/6391063/8fb6397f-12a7-4eaf-9e2b-65f563c89f97)

You can use `./Path/Of/Current/Field` (starts with `./`) to find a target from current field's hierarchy. This is useful when you want to show an image inside a prefab.

Using `/Path/Of/Current/Target` (starts with `/`) to find a target from current target's hierarchy

```csharp
// field object, then find the target in hierarchy
[InfoBox("Show Image under subPrefab/SR")]
[BelowImage("./SR", maxWidth: 40)] public GameObject subPrefab;

// find the target in current object's hierarchy
[InfoBox("Show Image under current GameObject/SubWithSpriteRenderer/SR")]
[BelowImage("/SubWithSpriteRenderer/SR", maxWidth: 40)] public string thisSub;
```
![show image in hierarchy](https://github.com/user-attachments/assets/805978e3-0bd0-4ad4-b16f-acbe3dc5f1e8)

#### `ParticlePlay` ####

A button to play a particle system of the field value, or the one on the field value.

Unity allows play ParticleSystem in the editor, but only if you selected the target GameObject. It can only play one at a time.

This decorator allows you to play multiple ParticleSystem as long as you have the expected fields.

Parameters:

*   `string groupBy = ""` for error grouping.

*   Allow Multiple: No

Note: because of the limitation from Unity, it can NOT detect if a `ParticleSystem` is finished playing

```csharp
[ParticlePlay] public ParticleSystem particle;
// It also works if the field target has a particleSystem component
[ParticlePlay, FieldType(typeof(ParticleSystem), false)] public GameObject particle2;
```

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/18ab2c32-9be9-49f5-9a3a-058fa4c3c7bd)](https://github.com/TylerTemp/SaintsField/assets/6391063/2473df2b-39fc-47bc-829e-eeb65c411131)

#### `ButtonAddOnClick` ####

Add a callback to a button's `onClick` event. Note this at this point does only supports callback with no arguments.

Note: `SaintsEditor` has a more powerful `OnButtonClick`. If you have `SaintsEditor` enabled, it's recommended to use `OnButtonClick` instead.

*   `string funcName` the callback function name
*   `string buttonComp=null` the button component name.

    If null, it'll try to get the button component by this order:

    1.  the field itself
    2.  get the `Button` component from the field itself
    3.  get the `Button` component from the current target

    If it's not null, the search order will be:

    1.  get the field of this name from current target
    2.  call a function of this name from current target

```csharp
using SaintsField;

[GetComponent, ButtonAddOnClick(nameof(OnClick))] public Button button;

private void OnClick()
{
    Debug.Log("Button clicked!");
}
```

![buttonaddonclick](https://github.com/TylerTemp/SaintsField/assets/6391063/9c827d24-677c-437a-ad50-fe953a07d6c2)

#### `OnEvent` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target `UnityEvent` (allows generic type) invoke event.

Parameters:

*   `string eventTarget` the target `UnityEvent`. If you have dot in it, it will first find the field (or property/function), then find the target event on the found field using the name after the dot(s) recursively.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

Example:

```csharp
public UnityEvent<int, int> intIntEvent;

[OnEvent(nameof(intIntEvent))]
public void OnInt2(int int1, int int2)  // dynamic parameter binding
{
}

[OnEvent(nameof(intIntEvent), value: 1)]
public void OnInt1(int int1)  // static parameter binding
{
}
```

![image](https://github.com/user-attachments/assets/14510933-bd6f-4e29-97b7-2cbe6de75c10)

Example of using dot(s):

```csharp
// CustomEventChild.cs
public class CustomEventChild : MonoBehaviour
{
    [field: SerializeField] private UnityEvent<int> _intEvent;
}

// CustomEventExample.cs
public class CustomEventExample : MonoBehaviour
{
    // it will find the `_intEvent` on the `_child` field
    [OnEvent(nameof(_child) + "._intEvent")]
    public void OnChildInt(int int1)
    {
    }
    
    [Expandable]
    public CustomEventChild _child;
}
```

![](https://github.com/user-attachments/assets/419700a4-a0cd-4cb7-8338-da651643c38a)


#### `OnButtonClick` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target button's click event.

Parameters:

*   `string buttonTarget=null` the target button. `null` to get it form the current target.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[OnButtonClick]
public void OnButtonClickVoid()
{
    Debug.Log("OnButtonClick Void");
}

[OnButtonClick(value: 2)]
public void OnButtonClickInt(int value)
{
    Debug.Log($"OnButtonClick ${value}");
}

[OnButtonClick(value: true)]
public void OnButtonClickBool(bool value)
{
    Debug.Log($"OnButtonClick ${value}");
}

[OnButtonClick(value: 0.3f)]
public void OnButtonClickFloat(float value)
{
    Debug.Log($"OnButtonClick ${value}");
}

private GameObject ThisGo => this.gameObject;

[OnButtonClick(value: nameof(ThisGo), isCallback: true)]
public void OnButtonClickComp(UnityEngine.Object value)
{
    Debug.Log($"OnButtonClick ${value}");
}
```

It'll display a UI that where the event is binded

![image](https://github.com/user-attachments/assets/79be0018-387f-427c-aacb-bfd4f7b43187)

#### `OnDropdownChanged` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target `TMP_Dropdown`'s `onValueChanged<int>` event.

Parameters:

*   `string buttonTarget=null` the target button. `null` to get it form the current target.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField;

[OnDropdownChanged]  // bind a void
public void DropdownChangedVoid()
{
}

[OnDropdownChanged]  // bind to receive the value
public void DropdownChangedInt(int index)
{
}

[OnDropdownChanged(value: "My Custom String")]  // bind with a static value callback
public void OtherMethodStr(string str)
{
}

[GetInSiblings] public TMP_Dropdown dropdown;

public TMP_Dropdown GetMyDropdown() => dropdown;

[OnDropdownChanged(nameof(GetMyDropdown))] // taget is a callback (support field/property/function)
public void BindFromOtherTarget(int dropdownIndex)
{
}
```

It'll display a UI that where the event is binded

![image](https://github.com/user-attachments/assets/63772474-ef7f-48b6-94ed-e11b025a7fb4)

#### `OnToggleChanged` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target `Toggle`'s `onValueChanged<bool>` event.

Parameters:

*   `string buttonTarget=null` the target button. `null` to get it form the current target.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField;

[OnToggleChanged]  // bind a void
public void ToggleChangedVoid()
{
}

[OnToggleChanged]  // bind to receive the value
public void ToggleChangedBool(bool isOn)
{
}

[OnToggleChanged(value: "My Custom String")]  // bind with a static value callback
public void OtherMethodStr(string str)
{
}

[GetInSiblings] public Toggle toggle;

public Toggle GetMyToggle() => toggle;

[OnToggleChanged(nameof(GetMyToggle))] // taget is a callback (support field/property/function)
public void BindFromOtherTarget(bool isOn)
{
}
```

It'll display a UI that where the event is binded

![image](https://github.com/user-attachments/assets/0f7763db-f95f-45a4-bef7-51d891dfb3e5)

#### `OnSliderChanged` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target `Slider`'s `onValueChanged<float>` event.

Parameters:

*   `string buttonTarget=null` the target button. `null` to get it form the current target.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField;

[OnSliderChanged]  // bind a void
public void SliderChangedVoid()
{
}

[OnSliderChanged]  // bind to receive the value
public void SliderChangedFloat(float value)
{
}

[OnSliderChanged(value: "My Custom String")]  // bind with a static value callback
public void OtherMethodStr(string str)
{
}

[GetInSiblings] public Slider slider;

public Slider GetMySlider() => slider;

[OnSliderChanged(nameof(GetMySlider))] // taget is a callback (support field/property/function)
public void BindFromOtherTarget(float s)
{
}
```

It'll display a UI that where the event is binded

![image](https://github.com/user-attachments/assets/6bf490ce-ba4c-4d53-bbc5-4d857d216f5a)

#### `OnInputField*` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

This is a method decorator, which will bind this method to the target `TMP_InputField`'s related event:

*   `OnInputFieldChanged`
*   `OnInputFieldEndEdit`
*   `OnInputFieldSelect`
*   `OnInputFieldDeselect`

Parameters:

*   `string buttonTarget=null` the target button. `null` to get it form the current target.
*   `object value=null` the value passed to the method. Note unity only support `bool`, `int`, `float`, `string` and `UnityEngine.Object`. To pass a `UnityEngine.Object`, use a string name of the target, and set the `isCallback` parameter to `true`
*   `bool isCallback=false`: when `value` is a string, set this to `true` to obtain the actual value from a method/property/field

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField;

[OnInputFieldEndEdit]  // bind a void
public void InputFieldEndEdit()
{
    Debug.Log("InputFieldEndEdit Void");
}

[OnInputFieldChanged]  // bind to receive the value
public void OnInputFieldChanged(string value)
{
    Debug.Log($"InputFieldChanged {value}");
}

[OnInputFieldSelect(value: "My Custom String")]  // bind with a static value callback
public void OtherMethodStr(string str)
{
    Debug.Log($"OtherMethod {str}");
}

[GetInSiblings] public TMP_InputField inputField;

public TMP_InputField GetMyInputField() => inputField;

[OnInputFieldDeselect(nameof(GetMyInputField))] // taget is a callback (support field/property/function)
public void BindFromOtherTarget(string val)
{
    Debug.Log($"BindFromOtherTarget {val}");
}
```

It'll display a UI that where the event is binded

![image](https://github.com/user-attachments/assets/09573a19-5b91-46d4-8605-4c0b3b536849)

#### `ColorPalette` ####

A simple color palette tool to select a color from a list of colors.

Use `Tools` - `Saints Field` - `Color Palette` to manage the color palette.

**Parameters**:

*   `string[] names`: the tags of the palette. If null, it'll use all the palette in the project. If it starts with `$`, then a property/callback will be invoked,
    which should returns a string (or a collection of string) for the tags.
*   Allow Multiple: No

```csharp
[ColorPalette] public Color allPalette;
```

[![video](https://github.com/user-attachments/assets/7cec6366-e731-4cd1-9d13-a6b0f0f2fa1c)](https://github.com/user-attachments/assets/e5b93ec2-ab77-47d9-9e3b-15f87fd5cecd)

`Tools` - `Saints Field` - `Color Palette`:

[![video](https://github.com/user-attachments/assets/526bb4e9-990b-4d7a-8bba-6293e880ee78)](https://github.com/user-attachments/assets/bb76243f-96cd-4452-b1c7-ae6886d08c25)

[![video](https://github.com/user-attachments/assets/f58da949-7d2a-4a52-b2d7-237d7747e88a)](https://github.com/user-attachments/assets/cbbe5269-09f3-49c1-ac02-5ea49d256d9d)

#### `OnInspectorInit` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Invoke a method when its target is initialized in the Inspector. The method can be an async or `IEnumerator` or a normal function. Any parameters must be optional. Returning value is ignored

```csharp
using SaintsField;

public bool error;
[ShowInInspector] private bool _ran;

[OnInspectorInit]
private void OnInspectorInit()
{
    _ran = true;

    if (error)
    {
        throw new Exception($"Expected Error! {GetId()}");
    }
    Debug.Log($"Init done {GetId()}");
}

[ShowInInspector] private bool _ranAsync;

[OnInspectorInit]
private IEnumerator OnInspectorAsync()
{
    yield return new WaitForSeconds(2);
    _ranAsync = true;
    if (error)
    {
        throw new Exception($"Expected Error! {GetId()}");
    }
    Debug.Log($"Async done {GetId()}");
}
```

[![video](https://github.com/user-attachments/assets/53901277-0c71-404c-a68b-a10b301da078)](https://github.com/user-attachments/assets/453d56ec-18b3-430b-ac19-42cb0d98bfbd)

#### `OnInspectorDispose` ####

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Invoke a method when its target is disposed from the Inspector. The method can be an async or `IEnumerator` or a normal function. Any parameters must be optional. Returning value is ignored

```csharp
using SaintsField;

public bool error;

[OnInspectorDispose]
private void OnInspectorDispose()
{
    if (error)
    {
        throw new Exception($"Expected Error! {GetId()}");
    }
    Debug.Log($"Dispose done {GetId()}");
}

[OnInspectorDispose]
private IEnumerator OnInspectorAsync()
{
    string id = GetId();

    yield return new WaitForSeconds(2);
    Debug.Log($"Dispose async done {id}");
}
```

#### `DateTime` ####

Allows you to pick a datetime using `long` type.

> [!TIP]
> This will requires you to manually convert `long` to `DateTime`.
> You may want to see [Extended Serialization](https://saintsfield.comes.today/extended-serialization) to directly serialize a `DateTime` type

```csharp
using SaintsField;

[DateTime]  // Save value in this
public long dt;
// Use this in script
public DateTime MyDateTime => new DateTime(dt);

[ShowInInspector] private long v => dt;
```

[![video](https://github.com/user-attachments/assets/2d3bdbce-c00e-4045-9efa-a825bedf0ad0)](https://github.com/user-attachments/assets/96441a7c-8cee-4614-b1e6-3843a193a1e4)

It works with `ShowInInspector`

```csharp
[ShowInInspector, DateTime]
private long ShowDt
{
    get => dt;
    set => dt = value;
}
```

![](https://github.com/user-attachments/assets/1a4716ce-5e2f-4645-aed8-3d8f6dbf40e2)

It works with `ShowInInspector`/`Button` parameters & return value

```csharp
[ShowInInspector]
[DateTime]
private long ShowDatetime([DateTime] long dt) => dt;

[Button]
[DateTime]
private long ShowDatetime([DateTime] long dt) => dt;
```

![](https://github.com/user-attachments/assets/d6a4b413-4fc6-44ca-a362-734fe147aa9d)

#### `TimeSpan` ####

Allows you to set a timespan using `long` type.

> [!TIP]
> This will requires you to manually convert `long` to `TimeSpan`.
> You may want to see [Extended Serialization](https://saintsfield.comes.today/extended-serialization) to directly serialize a `TimeSpan` type

```csharp
using SaintsField;

[DateTime]  // Save value in this
public long ts;
// Use this in script
public TimeSpan MyTimeSpan => new TimeSpan(dt);

[ShowInInspector] private long v => dt;

[ShowInInspector, TimeSpan]  // Show This as TimeSpan
private long _showTsLong;
```

![](https://github.com/user-attachments/assets/995de9da-0493-45b7-9b60-7d382b9efcb1)

It works with `ShowInInspector`

```csharp
[ShowInInspector, TimeSpan]
private long ShowTsLong
{
    get => dt;
    set => dt = value;
}
```

![](https://github.com/user-attachments/assets/2d4fa4fa-6c39-4b43-b842-ab2b40f43d63)

It works with `ShowInInspector`/`Button` parameters & return value

```csharp
[ShowInInspector]
[TimeSpan]
private long ShowTimeSpan([TimeSpan] long ts) => ts;

[Button]
[TimeSpan]
private long ShowTimeSpan([TimeSpan] long ts) => ts;
```

![](https://github.com/user-attachments/assets/f9b849f0-0605-4967-8108-17bf508401ff)

#### `Guid` ####

Allows you to set a Guid using `string` type.

You can pick a guid from new, empty, current prefab(or prefabs if it's nested), current scriptableObject, or current mono script

> [!TIP]
> This will requires you to manually convert `string` to `Guid`.
> You may want to see [Extended Serialization](https://saintsfield.comes.today/extended-serialization) to directly serialize a `Guid` type

```csharp
using SaintsField;

[Guid] public string guidString;
```

![](https://github.com/user-attachments/assets/73a2fa92-511a-417c-b3d6-67c4c5d4c83b)

Invalid input will get a notice

![](https://github.com/user-attachments/assets/3ba4ac5b-1661-4190-a62a-44bec0332f94)

It works with `ShowInInspector`

```csharp
[ShowInInspector, Guid]
public string ShowGuidString
{
    get => guidString;
    set => guidString = value;
}
```

![](https://github.com/user-attachments/assets/2f808cf6-159e-49d1-b0e7-af33cd311552)

It works with `ShowInInspector`/`Button` parameters & return value

```csharp
[ShowInInspector]
[Guid]
private string ShowGuid([Guid] string guidString) => guidString;

[Button]
[Guid]
private string ShowGuid([Guid] string guidString) => guidString;
```

![](https://github.com/user-attachments/assets/1f0e9e6d-4d74-48c4-b1e1-b55416d98bc9)

## Layout System ##

### Overview ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Layout system allows you to group severral target (field, property, button etc) together. It also allows you to box it with/without a title box or foldout box.

Member order metadata is generated by Roslyn in memory and compiled into each assembly. SaintsField creates no generated source or member-order cache files in `Assets` or `Library`.

The optional `Assets/Editor Default Resources/SaintsField/Config.SaintsFieldSourceParser.additionalfile` supports:

```text
debug = 0
disabled = 0
```

Set `debug = 1` to append diagnostics to `SaintsFieldSourceParser.txt` in the system temporary folder. Set `disabled = 1` to stop the parser without generating member metadata. If the config file does not exist, both values default to `0`.

The field can be groupd as:

```csharp
using SaintsField.Playa;

[LayoutStart("Group", ELayout.FoldoutBox)]
public int i1;
public int i2;

[LayoutStart("./Sub", ELayout.FoldoutBox)]
public string s1;
public string s2;

[LayoutEnd(".")]
public int i3;
public int i4;

[LayoutEnd]
public GameObjct out1;
public GameObjct out2;
```

![](https://github.com/user-attachments/assets/8b8342c0-166c-4df6-a345-0ec0c91b22c2)

You can also mix it with `Button` & `ShowInInspector`

```csharp
[LayoutStart("Left Hand", ELayout.FoldoutBox)]
public GameObject leftEquipment;
public int leftAttack;
[Button]
public void SetLeftHand() {}

[LayoutStart("Right Hand", ELayout.FoldoutBox)]
public GameObject rightEquipment;
public int rightAttack;
[Button]
public void SetRightHand() {}

[LayoutEnd]
public int hp;
public int mp;
```

![](https://github.com/user-attachments/assets/1368d7df-7505-44d3-8c03-703dce2f6fea)

All together showcase:

![](https://github.com/user-attachments/assets/53cb154e-2bb3-4cd1-a7eb-17ded8e943d5)

### `Layout` ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

A layout decorator to group fields.

*   `string groupBy` the grouping key. Use `/` to separate different groups and create subgroups.
*   `ELayout layout=ELayout.Vertical` the layout of the current group. Note this is a `EnumFlag`, means you can mix with options.
*   `bool keepGrouping=false`: See `LayoutStart` below
*   `float marginTop = -1f` add some space before the layout. `-1` for using default spacing.
*   `float marginBottom = -1f` add some space after the layout. `-1` for using default spacing.
*   `float paddingLeft = 0f` add space to the left of the layout content. Negative value supported
*   `float paddingRight = 0f` add space to the right of the layout content.

For more information, see `LayoutStart` below

### `LayoutStart` / `LayoutEnd` ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

`LayoutStart` allows you to continuously grouping fields with layout, until a new group appears. `LayoutEnd` will stop the grouping.

`LayoutStart(name)` is the same as `Layout(name, keepGrouping: true)`

For `LayoutStart`:

*   `string groupBy` the grouping key. Use `/` to separate different groups and create subgroups.
*   `ELayout layout=ELayout.Vertical` the layout of the current group. Note this is a `EnumFlag`, means you can mix with options.
*   `float marginTop = -1f` add some space before the layout. `-1` for using default spacing.
*   `float marginBottom = -1f` add some space after the layout. `-1` for using default spacing.
*   `float paddingLeft = 0f` add space to the left of the layout content. Negative value supported
*   `float paddingRight = 0f` add space to the right of the layout content.

For `LayoutEnd`:

*   `string groupBy=null` same as `Layout`. When `null`, close all existing groups.
*   `float marginTop = -1f`, `float marginBottom = -1f`, `float paddingLeft = 0f`, and `float paddingRight = 0f` update the layout being closed.

It supports `./SubGroup` to create a nested subgroup:

`ELayout` Options are:

*   `Vertical`
*   `Horizontal`
*   `LabelField` use Unity's label-input style layout. The first element will be used as `label`, and the rest as `input`
*   `Background` draw a background color for the whole group
*   `Title` show the title
*   `TitleOut` make `title` more visible. Add this will by default add `Title`. On `IMGUI` it will draw a separator between title and the rest of the content.
    On `UI Toolkit` it will draw a background color for the title.
*   `Foldout` allow to fold/unfold this group. If you have no `Tab` on, then this will automatically add `Title`
*   `Collapse` Same as `Foldout` but is collapsed by default.
*   `Tab` make this group a tab page separated rather than grouping it
*   `TitleBox` = `Background | Title | TitleOut`
*   `FoldoutBox` = `Background | Title | TitleOut | Foldout`
*   `CollapseBox` = `Background | Title | TitleOut | Collapse`

Example of title:

```csharp
[LayoutStart("Titled", ELayout.Title)]
public string t1;
public string t2;
public string t3;

[LayoutStart("Titled <color=Chartreuse>Box", ELayout.TitleBox)]
public string b1;
public string b2;
public string b3;

[LayoutStart("Titled<icon=d_orangeLight/>", ELayout.TitleOut)]
public string o1;
public string o2;
public string o3;
```

![](https://github.com/user-attachments/assets/92e03303-0209-497c-a297-66d3c7a900e3)

Example of foldout:

```csharp
[LayoutStart("Foldout", ELayout.Foldout)]
public string t1;
public string t2;
public string t3;

[LayoutStart("Foldout <color=DeepSkyBlue>Box", ELayout.Foldout |  ELayout.TitleBox)]
public string b1;
public string b2;
public string b3;

[LayoutStart("<icon=LensFlare Gizmo/>Foldout", ELayout.Foldout | ELayout.TitleOut)]
public string o1;
public string o2;
public string o3;
```

![](https://github.com/user-attachments/assets/f2d5a36d-7818-4738-ab67-9d49eb99d50c)

Example of tabs:

```csharp
[LayoutStart("Tabs", ELayout.Tab)]
[LayoutStart("./Tab1")]
public string t1;
public string t2;
public string t3;

[LayoutStart("../Tab2")]
public string b1;
public string b2;
public string b3;

[LayoutStart("../Tab3")]
public string o1;
public string o2;
public string o3;

// Mix with title

[LayoutStart("MixedTabs", ELayout.Tab | ELayout.TitleBox | ELayout.Foldout)]
[LayoutStart("./Tab1")]
public string mt1;
public string mt2;
public string mt3;

[LayoutStart("../Tab2")]
public string mb1;
public string mb2;
public string mb3;

[LayoutStart("../Tab3")]
public string mo1;
public string mo2;
public string mo3;

// Colors + Icons

[LayoutStart("Color Tab", ELayout.Tab)]

[LayoutStart("./<color=#FCBF07><icon=d_AudioClip Icon/>Music")]
public string m1;
public string m2;
public string m3;

[LayoutStart("../<color=#34F42B><icon=greenLight/>Light")]
public string l1;
public string l2;
public string l3;

[LayoutStart("../<color=#B0FC58><icon=d_Cloth Icon/>Skin")]
public string skin1;
public string skin2;
public string skin3;

[LayoutStart("../<color=Aquamarine><icon=d_Settings Icon/>Settings")]
public string s1;
public string s2;
public string s3;

[LayoutStart("../<color=Bisque><icon=d_UnityEditor.GameView/>Controller")]
public string g1;
public string g2;
public string g3;

[LayoutStart("../<color=CadetBlue><icon=star.png/>Favorite")]
public string f1;
public string f2;
public string f3;

[LayoutStart("../<color=Chartreuse><icon=AudioSource Gizmo/>Audio")]
public string a1;
public string a2;
public string a3;
```

![](https://github.com/user-attachments/assets/788df076-ae32-4b66-bca0-fdb05185e801)

![](https://github.com/user-attachments/assets/cb3df1b5-465c-46bf-92d6-f76531cd134d)

Example of horizental

```csharp
[LayoutStart("Horizontal", ELayout.Horizontal)]
public string t1;
public string t2;
public string t3;

[LayoutStart("HorizontalBox", ELayout.Horizontal | ELayout.TitleBox)]
public string b1;
public string b2;
public string b3;

[LayoutStart("HorizontalFoldout", ELayout.Horizontal | ELayout.FoldoutBox)]
public string o1;
public string o2;
public string o3;
```

![](https://github.com/user-attachments/assets/6e926991-b0ae-4221-be52-fac43a187968)

Use padding to make fields indent:

```csharp
using SaintsField.Playa;

public string top;  // no padding
[LayoutStart("Indent", paddingLeft: 18)]  // Unity's default padding value is 18
public int m1;
[LayoutStart("./Indent", paddingLeft: 18)]  // subgroup will inherent the last padding
public int m2;
[LayoutStart("./Indent", paddingLeft: 18)]
public int m3;

[LayoutEnd]
public int resetIndent;

[Separator(10)]

[LayoutStart("Top<icon=LensFlare Icon/>Box", ELayout.FoldoutBox, paddingLeft: -4)]  // get rid of the default padding
public int i1;
public int i2;

[LayoutStart("./Continue", paddingLeft: 12)]
public int nestedIndent;

[LayoutStart("./Continue", paddingLeft: 18)]
public int nestedIndent2;
```

![](https://github.com/user-attachments/assets/8e235cec-7b44-4376-ba5a-c50ff53620c6)

By combining `Layout` with `Seperator`/`InfoBox`, you can create some complex layout struct:

```csharp
[LayoutStart("Equipment", ELayout.TitleBox | ELayout.Vertical)]
[LayoutStart("./Head", ELayout.TitleBox)]
public string st;
public MyStruct inOneStruct;
[LayoutEnd(".")]

[LayoutStart("./Upper Body", ELayout.TitleBox)]

[InfoBox("Note：left hand can be empty, but not right hand", EMessageType.Warning)]

[LayoutStart("./Horizontal", ELayout.Horizontal)]

[LayoutStart("./Left Hand", ELayout.TitleBox)]
public string g11;
public string g12;
public MyStruct myStruct;
public string g13;

[LayoutStart("../Right Hand", ELayout.TitleBox)]
public string g21;
[LabelText("<color=lime><label/>")]
public string g22;
[LabelText("$" + nameof(g23))]
public string g23;

public bool toggle;
```

![image](https://github.com/user-attachments/assets/d2185e50-845a-47a5-abb4-fae0faac7ba4)

If titled box is too heavy, you can use `Separator` instead. See `Separator` section for more information

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

[LayoutStart("Root", ELayout.FoldoutBox)]
public string root1;
public string root2;

[LayoutStart("./Sub", ELayout.FoldoutBox)]  // equals "Root/Sub"
public string sub1;
public string sub2;
[LayoutEnd(".")]

[LayoutStart("./Another", ELayout.FoldoutBox)]  // equals "Root/Another"
public string another1;
public string another2;

[LayoutEnd(".")]  // equals "Root"
public string root3;  // this should still belong to "Root"
public string root4;

[LayoutEnd]  // this should close any existing group
public string outOfAll;

[LayoutStart("Tabs", ELayout.Tab | ELayout.Collapse)]
[LayoutStart("./Tab1")]
public string tab1Item1;
public int tab1Item2;
[LayoutEnd(".")]

[LayoutStart("./Tab2")]
public string tab2Item1;
public int tab2Item2;
```

![image](https://github.com/user-attachments/assets/ebd29cbe-cd84-4f76-8834-91d1ae44fd59)

example of using `LayoutStart` with `LayoutEnd`:

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

public string beforeGroup;

[LayoutStart("Group", ELayout.Background | ELayout.TitleOut)]
public string group1;
public string group2;  // starts from this will be automatically grouped into "Group"
public string group3;

[LayoutEnd("Group")]  // this will end the "Group"
public string afterGroup;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/ce1f52ce-9717-4929-95bf-a6dae580631e)

example of using new group name to stop grouping:

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

public string breakBefore;

[LayoutStart("break", ELayout.Background | ELayout.TitleOut)]
public string breakGroup1;
public string breakGroup2;

// this group will stop the grouping of "break"
[LayoutStart("breakIn", ELayout.Background | ELayout.TitleOut)]
public string breakIn1;
public string breakIn2;

[LayoutStart("break")]  // this will be grouped into "break", and also end the "breakIn" group
public string breakGroup3;
public string breakGroup4;

[LayoutEnd("break")]  // end, it will not be grouped
public string breakAfter;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/ab45aa2f-0dbb-44e4-be54-e17913e8aba9)

example of using `keepGrouping: false` to stop grouping, but keep the last one in group:

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;

public string beforeGroupLast;

[LayoutStart("GroupLast")]
public string groupLast1;
public string groupLast2;
public string groupLast3;
[Layout("GroupLast", ELayout.Background | ELayout.TitleOut)]  // close this group, but be included
public string groupLast4;

public string afterGroupLast;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/1aaf80f0-3505-42a9-bd33-27e6aac118a5)

`LabelField` allows you to make a standard Unity field-like combo input.

Example of changing label:

```csharp
[LayoutStart("LabelFieldSimple", ELayout.LabelField)]
[InfoBox("BOX!", EMessageType.None)]
[NoLabel] public int myI;
```

![](https://github.com/user-attachments/assets/906ce314-ab28-4248-bdf8-1ed3c3edb439)

Example of enable/disable field. (See also `PrefixToggle`)

```csharp
[LayoutStart("LabelFieldToggle", ELayout.LabelField)]
[LeftToggle] public bool enableMe;
[NoLabel, EnableIf(nameof(enableMe))] public int enableInt;
```

![](https://github.com/user-attachments/assets/9de66089-c7a2-4b8c-9d13-548d178bf19c)

Example of combo input field

```csharp
[LayoutStart("LabelSkill", ELayout.LabelField)]
[LayoutStart("./MyLabels")]  // we create a new sub layout to make multiple fields as "label"
public bool hasSkill;
[ShowIf(nameof(hasSkill)), NoLabel] public SkillName skill;

[LayoutStart("..")]  // close the "label" layout here
[ProgressBar(0, 100), NoLabel, EnableIf(nameof(hasSkill))] public int skillMp;
[PropRange(0, 100), EnableIf(nameof(hasSkill))] public float skillDamage;

// We can create more layout
[LayoutShowIf(nameof(skill), SkillName.Skill2)]
[LayoutStart("./My Other Fields", ELayout.Horizontal)]
[OptionsDropdown("A", "B", "C")]
public string level;
public string desc;
```

[![video](https://github.com/user-attachments/assets/246513ed-3a1b-44c8-8a47-0062e3f63e77)](https://github.com/user-attachments/assets/49fe5432-6b51-41da-a78a-811321975b8d)

### `LayoutCloseHere` / `LayoutTerminateHere` ###

> [!WARNING]
> You don't need this for most of the time. The new layout system can handle this quite well.

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Include the current field into the coresponding group, then:
*   `LayoutCloseHere` will close the most recent group, like a `LayoutEnd(".")`
*   `LayoutTerminateHere` will close all groups, like a `LayoutEnd`

`LayoutCloseHere` is useful when you're done with your subgroup, but you might add some field later, but at the point you don't have a field to put a `LayoutEnd`



```csharp
[LayoutStart("Tab", ELayout.TitleBox)] public string tab;

[LayoutStart("./1", ELayout.TitleBox)]
public string tab1Sub1;
public string tab1Sub2;
[LayoutCloseHere]
// same as: [Layout(".", keepGrouping: false), LayoutEnd(".")]
public string tab1Sub3;

// some feature day you might add some field below, `LayoutCloseHere` ensures you don't accidently include them into the subgroup
// ... you field added in the feature

[Button]
public void AFunction() {}
[Button]
public void BFunction() {}
```

![image](https://github.com/user-attachments/assets/c4ea66c9-2706-45fe-9fbf-c7a0023677c6)

`LayoutTerminateHere` is useful when you're done with your group, and your script is also done here (so nowhere to put `EndLayout`). Oneday you come back and add some new fields, this attribute can avoid them to be included in the group accidently.

```csharp
[LayoutStart("Tab", ELayout.TitleBox)] public string tab;

[LayoutStart("./1", ELayout.TitleBox)]
public string tab1Sub1;
public string tab1Sub2;
[LayoutTerminateHere]
// same as: [Layout("."), LayoutEnd]
public string tab1Sub3;

[Button]
public void AFunction() {}
[Button]
public void BFunction() {}
```

![image](https://github.com/user-attachments/assets/b5afa6ae-3d44-4499-b0b9-3b5ba96c24a3)

### `LayoutDisableIf` / `LayoutEnableIf` ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Disable or enable an entire layout group. These attributes will work on the first layout underneath it.

Arguments:

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition.

*   AllowMultiple: Yes

You can use multiple `LayoutDisableIf`, `LayoutEnableIf`, and even a mix of the two.

For `LayoutDisableIf`: The layout group will be disabled if **ALL** condition is true (`and` operation)

For `LayoutEnableIf`: The layout group will be enabled if **ANY** condition is true (`or` operation)

For multiple attributes: The layout group will be disabled if **ANY** condition is true (`or` operation)

It also supports sub-field, and value comparison like `==`, `>`, `<=`. Read more in the "Syntax for Show/Hide/Enable/Disable/Required-If" section.

```csharp
using SaintsField.Playa;

public bool editableMain;

[LayoutEnableIf(nameof(editableMain))]
[LayoutStart("Main", ELayout.FoldoutBox)]
public bool editable1;

[LayoutEnableIf(nameof(editable1))]
[LayoutStart("./1", ELayout.FoldoutBox, marginBottom: 10)]
public int int1;
public string string1;

[LayoutStart("..")]
public bool editable2;

[LayoutEnableIf(nameof(editable2))]
[LayoutStart("./2", ELayout.FoldoutBox)]
public int int2;
public string string2;

[LayoutEnd]
[Space]
public string layoutEnd;
```

[![video](https://github.com/user-attachments/assets/f437ebe4-b4f0-4d3e-be8b-646dbdb74eca)](https://github.com/user-attachments/assets/fac5fce5-6458-4853-893c-23fa50f84872)

### `LayoutShowIf` / `LayoutHideIf` ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

Show or hide an entire layout group. These attributes will work on the first layout underneath it.

Arguments:

*   (Optional) `EMode editorMode`

    Condition: if it should be in edit mode, play mode for Editor or in some prefab stage. By default, (omitting this parameter) it does not check the mode at all.

    See `Misc` - `EMode` for more information.

*   `object by...`

    callbacks or attributes for the condition.

*   Allow Multiple: Yes

You can use multiple `LayoutShowIf`, `LayoutHideIf`, and even a mix of the two.

For `LayoutShowIf`: The layout group will be shown if **ALL** condition is true (`and` operation)

For `LayoutHideIf`: The layout group will be hidden if **ANY** condition is true (`or` operation)

For multiple attributes: The layout group will be shown if **ANY** condition is true (`or` operation)

```csharp
using SaintsField.Playa;

public bool visibleMain;

[LayoutShowIf(nameof(visibleMain))]
[LayoutStart("Main", ELayout.FoldoutBox)]
public bool visible1;

[LayoutShowIf(nameof(visible1))]
[LayoutStart("./1", ELayout.FoldoutBox, marginBottom: 10)]
public int int1;
public string string1;

[LayoutStart("..")]
public bool visible2;

[LayoutShowIf(nameof(visible2))]
[LayoutStart("./2", ELayout.FoldoutBox)]
public int int2;
public string string2;

[LayoutEnd]
[Space]
public string layoutEnd;
```

[![video](https://github.com/user-attachments/assets/f437ebe4-b4f0-4d3e-be8b-646dbdb74eca)](https://github.com/user-attachments/assets/fac5fce5-6458-4853-893c-23fa50f84872)

## Handles ##

### Overview ###

`Handles` is drawn in the scene view instead of inspector.

When using handles (except `SceneViewPicker` and `DrawLabel`), you can use `shift` + `right click` in scene to show/hide some handles.

![image](https://github.com/user-attachments/assets/d86350c6-bd97-43d0-a7ef-1c959cd22364)

### `SceneViewPicker` ###

Allow you to pick a target from a scene view, then assign it into your field.

Once clicked the picking icon, use left mouse to choose a target. Once a popup is displayed, choose the target you want.

If you just want the closest one, just click, then click again (because the closest one is always at the position of your cursor)

Usage:

*   Left Mouse: pick; when popup is displayed, click away to close the popup
*   Middle Mouse: cancel

```csharp
using SaintsField;

[SceneViewPicker] public Collider myCollider;
// works with SaintsInterface
[SceneViewPicker] public SaintsObjInterface<IInterface1> interf;

// a notice will diplay if no target is found
[SceneViewPicker] public NoThisInScene noSuch;
// works for list elements too
[SceneViewPicker] public Object[] anything;
```

[![video](https://github.com/user-attachments/assets/2f51ce8f-145e-4216-bd00-30ca1081ab4d)](https://github.com/user-attachments/assets/b994cc62-ad92-419e-9b6e-5029d662b601)

This feature is heavily inspired by [Scene-View-Picker](https://github.com/RoyTheunissen/Scene-View-Picker)! If you like this feature, please consider go give them a star!

Because Scene-View-Picker does not [provide API for script calling](https://github.com/RoyTheunissen/Scene-View-Picker/issues/4), I have to completely re-write the logic for in SaintsField instead of depended on it.

### `DrawLabel` ###

Draw a text in the view scene where the field object is. The decorated field need to be either a `GameObject`/`Component` or a `Vector3`/`Vector2`.

This is useful if you want to track an object's state (e.g. a character's basic states) in the scene.

Parameters:

*   [Optional] `EColor eColor`: color of the label. Default is white.
*   `string content = null`: the label text to show. Starting with `$` to make it an attribute/callback. `null` means using the field's name.
*   `string space = "this"`: when using on a `Vector3` or `Vector2`, `"this"` means using current object as the space container, null means world space, otherwise use the space from this callback/field value.
*   `string color = null`: use a html color if this starts with `#`, otherwise use a callback/field value as the color.

You can also use `DrawLabelShowIf`/`DrawLabelHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

[DrawLabel("Test"), GetComponent]
public GameObject thisObj;

[Serializable]
public enum MonsterState
{
    Idle,
    Attacking,
    Dead,
}

public MonsterState monsterState;

[DrawLabel(EColor.Yellow ,"$" + nameof(monsterState))] public GameObject child;
```

![draw-label](https://github.com/user-attachments/assets/4f1ec6e7-fed9-4889-9920-d2d2a9b8c0a9)


### `PositionHandle` ###

Draw and use a position handle in the scene. If The decorated field is a `GameObject`/`Component`, the handle will just it's position. If the field is a `Vector3`/`Vector2`, the handle will write the world/local position to the field.

Parameters:

*   `string space="this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value. Only works for `Vector3`/`Vector2` type.

You can use right click to show/hide handles.

You can also use `PositionHandleShowIf`/`PositionHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`. 

Example of using it with vector types + `DrawLabel`:

```csharp
using SaintsField;

[PositionHandle(space: null), DrawLabel(nameof(worldPos3), space: null)] public Vector3 worldPos3;
[PositionHandle(space: null), DrawLabel(nameof(worldPos2), space: null)] public Vector2 worldPos2;

[PositionHandle, DrawLabel(nameof(localPos3))] public Vector3 localPos3;
[PositionHandle, DrawLabel(nameof(localPos2))] public Vector2 localPos2;
```

[![video](https://github.com/user-attachments/assets/16a85513-ad65-4da7-9fec-a3388af9ff43)](https://github.com/user-attachments/assets/b74cf98d-c83d-4eb3-ba8d-4baeb8f49e1d)

Example of using with objects:

```csharp
using SaintsField;

[PositionHandle, DrawLabel("$" + nameof(LabelName)), GetComponentInChildren(excludeSelf: true)]
public MeshRenderer[] meshChildren;

private string LabelName(MeshRenderer target, int index) => $"{target.name}[{index}]";
```

[![video](https://github.com/user-attachments/assets/e8971069-182e-4ea6-b23a-4dc93fc05457)](https://github.com/user-attachments/assets/358001c8-f433-40e9-8a61-2fc63f9998c6)

### `RotationHandle` ###

Draw a rotation handle on the target to adjust.

*   If it's a GameObject or Component, rotate the target
*   If it's a Quaternion, save the rotation to the target. The parent space is decided by the `space` parameter
*   If it's a Vector3, save the rotation as Vector3. Note: quaternion converting to Vector3 will have value flicking (because quaternion is actually a 4-demision value). You can still convert between the two types, but the number value of each axis may not "look" correct when you drag the handle. For example, you may notice all axis value changes when you only drag one.
*   If it's a number (int, double, float, long etc.), use it as the z-axis rotation.

**Parameters**

*   `string space = "this"`: : parent of the rotation. When using `this`, use the current object as target space. When using `null`, use world space.
    Otherwise, use the target field/callback as the parent.
*   `float posXOffset = 0f`: local position offset at the x axis
*   `float posYOffset = 0f`: local position offset at the y axis
*   `float posZOffset = 0f`: local position offset at the z axis
*   `string posOffsetCallback = null`: use a field/callback as the local position offset. Must return a Vector3.

You can also use `RotationHandleShowIf`/`RotationHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

[RotationHandle]  // make a target always show rotation handle by default
public GameObject go;

// make a vector3 rotation as a local rotation inside go
[RotationHandle(nameof(go))]
[OnValueChanged(nameof(ApplyRotToChild))]  // let's see the changes in real time
public Quaternion rotationInside;

public Transform applyTo;
private void ApplyRotToChild(Quaternion rotation)
{
    // Debug.Log(rotation);
    applyTo.transform.localRotation = rotation;
}

[RotationHandle] public float rotationZFor2D;  // in 2D game usually only z axis works

// lets lock x, z to 0 using MinValue/MaxValue
[MinValue(position0: 0, position2: 0)]
[MaxValue(position0: 0, position2: 0)]
[RotationHandle]
public Quaternion quaternionLock;
```

[![video](https://github.com/user-attachments/assets/36b76ac1-ee33-4566-a7c3-3b48e0c31329)](https://github.com/user-attachments/assets/669ba376-0a53-4ced-be4d-2fc6a265ceb2)

### `ScaleHandle` ###

Draw a scale handle on the target to adjust.

*   If it's a Vector2, save the scale as Vector2
*   If it's a Vector2Int, save the scale as Vector2Int
*   If it's a Vector3, save the scale as Vector3
*   If it's a Vector3Int, save the scale as Vector3Int
*   If it's a number (int, double, float, long etc.), use it as a uniform xyz scale. When write back from the handle, save the x value.

**Parameters**

*   `string space = "this"`: parent of the handle. When using `this`, use the current object as target space. When using `null`, use world space.
    Otherwise, use the target field/callback as the parent.
*   `float posXOffset = 0f`: local position offset at the x axis
*   `float posYOffset = 0f`: local position offset at the y axis
*   `float posZOffset = 0f`: local position offset at the z axis
*   `string posOffsetCallback = null`: use a field/callback as the local position offset. Must return a Vector3.

You can also use `ScaleHandleShowIf`/`ScaleHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

[ScaleHandle] public Vector3 localScale3 = Vector3.one;
[ScaleHandle] public Vector2 localScale2 = Vector2.one;
[ScaleHandle] public Vector3Int localScale3Int = Vector3Int.one;
[ScaleHandle] public float uniformScale = 1f;

public Transform root;

// use callback target as handle parent space
[ScaleHandle(nameof(root))]
[OnValueChanged(nameof(ApplyScaleToChild))]
public Vector3 scaleInside;

public Transform applyTo;
private void ApplyScaleToChild(Vector3 scale)
{
    applyTo.transform.localScale = scale;
}
```

[![video](https://github.com/user-attachments/assets/53570ab0-84d5-45fc-b719-8c3bf3aa6026)](https://github.com/user-attachments/assets/4c8ff24d-09e1-4c46-8a39-c2d44cd80c87)

### `DrawLine` ###

Draw a line between different objects. The decorated field need to be a `GameObject`/`Component` or a `Vector3`/`Vector2`, or a list/array of them.

You can use right click to show/hide handles.

Parameters:

*   `string start = null`: where does the line start. `null` for the current field.
*   `int startIndex = 0`: when `start` is not `null`, and the start is a list/array, specify the index of the start.
*   `string startSpace = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `string end = null`: where does the line end. `null` for the current field.
*   `int endIndex = 0`: when `end` is not `null`, and the end is a list/array, specify the index of the end.
*   `string endSpace = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.
*   `float dotted = -1f`: when `>=0`, draw dotted line instead.

You can also use `DrawLineShowIf`/`DrawLineHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

And also `DrawLineFrom`, `DrawLineTo` as a shortcut to connect current field with another:

*   `string target = null`: target point of the line from current field
*   `int targetIndex = 0`: if the target is a list/array, specify the index of the target.
*   `string targetSpace = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `string space = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.
*   `float dotted = -1f`: when `>=0`, draw dotted line instead.

You can also use `DrawLineFromShowIf`/`DrawLineFromHideIf` and `DrawLineToShowIf`/`DrawLineToHideIf` to control their visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

[SerializeField, GetComponent, DrawLabel("Entrance"),
 // connect this to worldPos[0]
 DrawLineTo(target: nameof(localPos), targetIndex: 0, targetSpace: Space.Self),
] private GameObject entrance;

[
    // connect every element in the list
    DrawLine(color: EColor.Green, endSpace: Space.Self),
    // connect every element to the `centerPoint`
    DrawLineTo(target: nameof(centerPoint), color: EColor.Red, colorAlpha: 0.4f),

    DrawLabel("$" + nameof(PosIndexLabel)),
]
public Vector3[] localPos;

[DrawLabel("Center")] public Vector3 centerPoint;

[DrawLabel("Exit"), GetComponentInChildren(excludeSelf: true),
 // connect worldPos[0] to this
 DrawLineFrom(target: nameof(localPos), targetIndex: -1, targetSpace: Space.Self),
] public Transform exit;

private string PosIndexLabel(Vector3 pos, int index) => $"[{index}]\n{pos}";
```

![image](https://github.com/user-attachments/assets/cdfca17a-1a11-4517-a6ff-8f7e90ec4e8a)

### `SaintsArrow` ###

Note: this feature requires [`SaintsDraw` 4.0.5](https://github.com/TylerTemp/SaintsDraw) installed

Draw an arrow between different objects. The decorated field need to be a `GameObject`/`Component` or a `Vector3`/`Vector2`, or a list/array of them.

Parameters:

*   `string start = null`: where does the arrow start. `null` for the current field.
*   `int startIndex = 0`: when `start` is not `null`, and the start is a list/array, specify the index of the start.
*   `string startSpace = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `string end = null`: where does the arrow end. `null` for the current field.
*   `int endIndex = 0`: when `end` is not `null`, and the end is a list/array, specify the index of the end.
*   `string endSpace = "this"`: the containing space. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.
*   `float dotted = -1f`: when `>=0`, draw dotted line instead.
*   `float headLength = 0.5f`: the length of the arrow head.
*   `float headAngle = 20.0f`: the angle of the arrow head.

You can also use `SaintsArrowShowIf`/`SaintsArrowHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

Specially
1.  using on an array/list without specifying `start` and `end` will arrow-connect the element from first to last.
2.  `startIndex` & `endIndex` can be negative, which means to count from the end. `-1` means the last element.

A complex showcase:

```csharp
using SaintsField;

[SerializeField, GetComponent, DrawLabel("Entrance"),
 // connect this to worldPos[0]
 SaintsArrow(end: nameof(worldPos), endIndex: 0, endSpace: Space.Self),
] private GameObject entrance;

[
    // connect every element in the list
    SaintsArrow(color: EColor.Green, startSpace: Space.Self, headLength: 0.1f),
    // connect every element to the `centerPoint`
    SaintsArrow(start: nameof(centerPoint), color: EColor.Red, startSpace: Space.Self, endSpace: Space.Self, headLength: 0.1f, colorAlpha: 0.4f),

    PositionHandle,
    DrawLabel("$" + nameof(PosIndexLabel)),
]
public Vector3[] worldPos;

[DrawLabel("Center"), PositionHandle] public Vector3 centerPoint;

[DrawLabel("Exit"), GetComponentInChildren(excludeSelf: true), PositionHandle,
 // connect worldPos[0] to this
 SaintsArrow(start: nameof(worldPos), startIndex: -1, startSpace: Space.Self),
] public Transform exit;

private string PosIndexLabel(Vector3 pos, int index) => $"[{index}]\n{pos}";
```

[![video](https://github.com/user-attachments/assets/39003fcf-bc20-40e8-947c-c14829d9d357)](https://github.com/user-attachments/assets/44982e29-edc6-4c3e-892e-228b134d0bb2)

### `ArrowHandleCap` ###

Like `SaintsArrow` but using Unity's default `ArrowHandleCap` to draw. (No dependency required)

Draw an arrow between different objects. The decorated field need to be a `GameObject`/`Component` or a `Vector3`/`Vector2`, or a list/array of them.

Parameters:

*   `string start = null`: where does the arrow start. `null` for the current field.
*   `int startIndex = 0`: when `start` is not `null`, and the start is a list/array, specify the index of the start.
*   `Space startSpace = Space.World`: if the start is a `Vector3`/`Vector2`, should it be in world space or local space.
*   `string end = null`: where does the arrow end. `null` for the current field.
*   `int endIndex = 0`: when `end` is not `null`, and the end is a list/array, specify the index of the end.
*   `Space endSpace = Space.World`: if the end is a `Vector3`/`Vector2`, should it be in world space or local space.
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.
*   `float dotted = -1f`: when `>=0`, draw dotted line instead.

You can also use `ArrowHandleCapShowIf`/`ArrowHandleCapHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

Specially
1.  using on an array/list without specifying `start` and `end` will arrow-connect the element from first to last.
2.  `startIndex` & `endIndex` can be negative, which means to count from the end. `-1` means the last element.

Example:

```csharp
using SaintsField;

[SerializeField, GetComponent, DrawLabel("Entrance"),
 // connect this to worldPos[0]
 ArrowHandleCap(end: nameof(worldPos), endIndex: 0),
] private GameObject entrance;

[
    // connect every element in the list
    ArrowHandleCap(eColor: EColor.Green),
    // connect every element to the `centerPoint`
    ArrowHandleCap(end: nameof(centerPoint), eColor: EColor.Red),

    PositionHandle,
    DrawLabel("$" + nameof(PosIndexLabel)),
]
public Vector3[] worldPos;

[DrawLabel("Center"),
 PositionHandle
] public Vector3 centerPoint;

[DrawLabel("Exit"), GetComponentInChildren(excludeSelf: true),
 PositionHandle,
 // connect worldPos[0] to this
 ArrowHandleCap(start: nameof(worldPos), startIndex: -1),
] public Transform exit;

private string PosIndexLabel(Vector3 pos, int index) => $"[{index}]\n{pos}";
```

![image](https://github.com/user-attachments/assets/e78c94c0-803b-436d-b8ff-ba319aefbe93)

### `DrawWireDisc` ###

Like Unity's [`DrawWireDisc`](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Handles.DrawWireDisc.html)， this attributes allows you to draw a disc in the scene.

The field can be a `GameObject`, a `Component`, a `Vector2`(2D game), a `Vector3` (3D game), or a number.

You can specify which parent you want the circle be, the rotate/offset/facing of the circle, and color of course.

Parameters:

*   `float radius = 1f`: radis of the disk. If the target field is a number, use the field's value instead
*   `string radiusCallback = null`: use a callback or a field value as the radius. If the target field is a number, use the field's value instead
*   `string space = "this"`: the containing space of the disc. `this` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `float norX = 0f, float norY = 0f, float norZ = 1f`: `Vector3` direction for the `normal` (facing) of the disc. It's facing forward by default
*   `string norCallback = null`: use a callback or a field value as the normal direction, the value must be a `Vector3`
*   `float posXOffset = 0f, float posYOffset = 0f, float posZOffset = 0f`: `Vector3` position offset for the disc related to the `space`
*   `string posOffsetCallback = null`: use a callback or a field value as the position offset. The value must be a `Vector3`
*   `float rotX = 0f, float rotY = 0f, float rotZ = 0f`: rotation of the disc related to `space`
*   `string rotCallback = null`: use a callback or a field value as the rotation. The value must be a `Quaternion`
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.

You can also use `DrawWireDiscShowIf`/`DrawWireDiscHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

// Draw a circle for my character
[DrawWireDisc(radis: 0.2f, EColor.Yellow)] public MyCharacter character2D;

// Draw a circle on the ground for my character (disc facing upward)
// the hight from center to the ground is 0.5f
[DrawWireDisc(norY: 1, norZ: 0, posYOffset: -0.5f)] public MyCharacter character3D;

// Make a struct to let it follow
[Serializable]
public struct PlayerWeapon
{
    [PositionHandle(Space.Self)]
    [DrawWireDisc]
    public Vector3 firePointOffset;

    // your other fields
}
```

[![video](https://github.com/user-attachments/assets/0627d463-5f29-4cba-ac2c-b8a7b1f1106a)](https://github.com/user-attachments/assets/37e48f8a-906b-407c-8d95-6faa5210517c)

A simple example to show debugging a player's alert/idle range:

```csharp
[GetComponent]
[DrawWireDisc(norY: 1, norZ: 0, posYOffset: -1f, color: nameof(curColor), radiusCallback: nameof(curRadius))]
[DrawLabel(EColor.Brown, "$" + nameof(curStatus))]
public Transform player;

[Range(1f, 1.5f)] public float initRadius;
[Range(1f, 1.5f)] public float alertRadius;

[AdvancedDropdown] public Color initColor;
[AdvancedDropdown] public Color alertColor;

public Transform enemy;

[InputAxis] public string horizontalAxis;
[InputAxis] public string verticalAxis;

[ShowInInspector]
private Color curColor;

[ShowInInspector] private float curRadius = 0.5f;
[ShowInInspector] private string curStatus = "Idle";

private void Awake()
{
    curColor = initColor;
    curRadius = initRadius;
}

public void Update()
{
    Vector3 playerPos = player.position;
    Vector3 enemyPos = enemy.position;

    float distance = Vector3.Distance(playerPos, enemyPos);

    float nowRadius = distance < alertRadius ? alertRadius : initRadius;
    Color nowColor = distance < alertRadius ? alertColor : initColor;
    curStatus = distance < alertRadius ? "Alert" : "Idle";

    curRadius = Mathf.Lerp(curRadius, nowRadius, Time.deltaTime * 10);
    curColor = Color.Lerp(curColor, nowColor, Time.deltaTime * 10);

    float horizontal = Input.GetAxis(horizontalAxis);
    float vertical = Input.GetAxis(verticalAxis);

    Vector3 move = new Vector3(horizontal, 0, vertical);
    player.Translate(move * Time.deltaTime * 3);
}
```

[![video](https://github.com/user-attachments/assets/ce94f758-7a72-442e-9ced-a972cd0783a9)](https://github.com/user-attachments/assets/2d12f926-bc66-4c41-8dfd-92bdf81ba55d)

### `SphereHandleCap` ###

Draw a sphere in the scene like Unity's [`SphereHandleCap`](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Handles.SphereHandleCap.html).

**Parameters**:

*   `float radius = 1f`: radius of the sphere. If the target field is a number, use the field's value instead
*   `string radiusCallback = null`: use a callback or a field value as the radius
*   `string space = "this"`: the containing space of the sphere. `"this"` means using the current target, `null` means using the world space, otherwise means using a callback or a field value
*   `float posXOffset = 0f, float posYOffset = 0f, float posZOffset = 0f`: `Vector3` position offset for the sphere related to the `space`
*   `string posOffsetCallback = null`: use a callback or a field value as the position offset. The value must be a `Vector3`
*   `EColor eColor = EColor.White`: color
*   `float alpha = 1f`: the alpha of the color. Not works with `color`.
*   `string color = null`: the color of the line. If it starts with `#`, use html hex color, otherwise use as a callback. This overrides the `eColor`.

You can also use `SphereHandleCapShowIf`/`SphereHandleCapHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
[DrawLine]  // also draw the lines
[SphereHandleCap(color: "#FF000099", radius: 0.1f)]
public Vector3[] localPos;

[SphereHandleCap(radius: 0.1f)]
public GameObject[] objPos;  // use obj's position
```

![image](https://github.com/user-attachments/assets/4f31ad1e-1818-409c-91ae-48f4e766a8fb)

### `RadiusHandle` ###

adjust a radius in scene. Support setting parent, offset, and colors.

The target filed must be number types, like int, float, double, long, short, etc.

**Parameters**

*   `string space = "this"`: parent of the radius. When using `this`, use the current object as target space. When using `null`, use world space and no rotation at all. 
     Otherwise, use the target field/callback as the parent.
*   `float posXOffset = 0f`: local position offset at the x axis
*   `float posYOffset = 0f`: local position offset at the y axis
*   `float posZOffset = 0f`: local position offset at the z axis
*   `string posOffsetCallback = null`: use a field/callback as the local position offset. Must return a Vector3.
*   `EColor eColor = EColor.White`: color of the handle
*   `float alpha = 1f`: color's alpha of the handle
*   `string color = null`: use a color for the handle. If starts with `#`, a hex color is used. Otherwise, use the target field/callback which the value/return-value must be a Color.

You can also use `RadiusHandleShowIf`/`RadiusHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
[RadiusHandle] public float floatRadius;

[Space]

public GameObject scaleTarget;
public Vector3 positionOffset;

[RadiusHandle(
    space: nameof(scaleTarget),  // parent space
    posOffsetCallback: nameof(positionOffset),  // can be field/property/callback for local position offset
    eColor: EColor.Blue)]
public double doubleRadius;
```

[![video](https://github.com/user-attachments/assets/8488e213-49b3-4901-a033-1ac4a6f97e8e)](https://github.com/user-attachments/assets/40b24511-89d2-421a-ab5f-64e7323bd26f)

### `SliderHandle` ###

Draw a one-axis slider handle in scene to adjust number/vector values as distance.

The target field supports Unity serialized number types (`int`, `uint`, `long`, `ulong`, `float`, `double`, etc.) and vector types (`Vector2`, `Vector2Int`, `Vector3`, `Vector3Int`, `Vector4`).
For vector types, the result is written back to all components (`x/y/z/w`) with the same value.

This is useful as a ruler.

**Parameters**

*   `string space = "this"`: parent space.  
    `this` uses current target transform, `null` uses world space behavior, otherwise use target field/callback transform.
*   `float directionX = 0f, float directionY = 1f, float directionZ = 0f`: direction axis.
*   `string directionCallback = null`: callback/field/property for direction (`Vector3`).
*   `float size = -1f`: handle size. If `size <= 0`, it uses constant screen-space size (no scale in camera distance).
*   `float snap = -1f`: snap distance. If `snap <= 0`, snapping is disabled.
*   `float posXOffset = 0f, float posYOffset = 0f, float posZOffset = 0f`: local position offset.
*   `string posOffsetCallback = null`: callback/field/property for position offset (`Vector3`).
*   `EColor eColor = EColor.White`: color of slider handle.
*   `float alpha = 1f`: alpha of the color.
*   `string color = null`: optional hex color (`#...`) or callback.

You can also use `SliderHandleShowIf`/`SliderHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;

[SliderHandle] public float defaultLength = 1f;

[Space]
[GetInChildren] public GameObject anotherSpace;

// Make it in local space of another object
// and change the direction too.
// `vector` types will get all axis the same value
[SliderHandle(space: nameof(anotherSpace), directionX: 1, directionY: 1, eColor: EColor.Green)] public Vector2 upShot;
```

[![video](https://github.com/user-attachments/assets/bd951ccc-27b9-4ca9-8390-a41048ba4130)](https://github.com/user-attachments/assets/2f7f48c4-9024-4173-8b96-50a39c1c4cf7)

### `PrimitiveBoundsHandle` ###

Draw a rect handle (for `Rect`, `RectInt`) or bounds handle (for `Bounds`, `BoundsInt`) to adjust corresponding values of the field.

**Parameters**:

*   `string space = "this"`: parent of the rect/bounds. When using `this`, use the current object as target space. When using `null`, use world space and no rotation at all.
    Otherwise, use the target field/callback as the parent.
*   `float posXOffset = 0f`: local position offset at the x axis
*   `float posYOffset = 0f`: local position offset at the y axis
*   `float posZOffset = 0f`: local position offset at the z axis
*   `string posOffsetCallback = null`: use a field/callback as the local position offset. Must return a Vector3.
*   `EColor eColor = EColor.White`: color of the handle
*   `float alpha = 1f`: color's alpha of the handle
*   `string color = null`: use a color for the handle. If starts with `#`, a hex color is used. Otherwise, use the target field/callback which the value/return-value must be a Color.

You can also use `PrimitiveBoundsHandleShowIf`/`PrimitiveBoundsHandleHideIf` to control its visibility programmatically. They share the same syntax as `ShowIf`/`HideIf`.

```csharp
using SaintsField;
[PrimitiveBoundsHandle] public Rect rect;
[PrimitiveBoundsHandle(eColor: EColor.Aqua)] public RectInt rectInt;
```

[![video](https://github.com/user-attachments/assets/37dcfe56-be32-40be-9e35-81fec9afb9aa)](https://github.com/user-attachments/assets/dd9a894d-709a-46f3-b16c-f67c9d257293)

```csharp
using SaintsField;

[PrimitiveBoundsHandle] public Bounds bounds;
[PrimitiveBoundsHandle(eColor: EColor.Aqua)] public BoundsInt boundsInt;
```

[![video](https://github.com/user-attachments/assets/6afd879a-724c-4f50-9524-4fef0c0497e2)](https://github.com/user-attachments/assets/7a7c387a-64ef-4219-99db-b492accd13f6)

## Component Header ##

### Overview ###

Component Header allows you to draw extra stuffs on a component like this:

![image](https://github.com/user-attachments/assets/18385c3d-bc65-4761-a1be-a406a731d963)

If you have `SaintsEditor` enabled, this works by default.

(If you can not enable `SaintsEditor`, it can work as stand-alone, go `Tools` - `Saints Field` - `Enable Stand-Alone Header GUI Support`)

### Runtime Saver ###

> [!NOTE]
> This feature is enabled by default and no `SaintsEditor` required

When in play mode, an save icon will display on the component:
*   If saved, the saved value will be write back to component once you exit play mode.
*   If you accidentally saved, right click on save icon and click "Remove Saved Values", the changes in runtime will not be write back for this component
*   To remove a component, right click on save icon and click "Destroy And Save"
*   To add a new component, after adding it, click save icon in the component header

> [!NOTE]
> For prefabs which are already drop in scene, the saver will looking for it by hierarchy path instead of globalObjectId (because prefabs in scene get two different ids in play/edit mode). If you change the hierarchy path (rename, or change parents), the saved value will be lost. Only prefabs in scene has this issue

(Disable this function in `Tools` - `Saints Field` - `Edit Config...` - `Component Runtime Save`)

[![video](https://github.com/user-attachments/assets/2b445a4d-e650-44ed-a7f3-2e5224e806cf)](https://github.com/user-attachments/assets/1fa4a1d6-e2c6-4cb1-8c86-24aae447d8c4)

Example of undo save, and save to destroy

[![video](https://github.com/user-attachments/assets/0c47af56-d119-48e1-b050-f3055163579a)](https://github.com/user-attachments/assets/4ab7738d-88b2-4ee8-a655-0477146411df)

### `HeaderButton` / `HeaderLeftButton` ###

Draw a button in the component header. Method which returns an `IEnumerator` will start a coroutine

Arguments:

*   `string label = null`: label of the button. `null` means using function name. If starts with `$`, then a dynamic label will be created to use a field/property/callback as label. Dynamic label when returning null or empty string will hide the button. Rich Label supported.
*   `string toolTip = null`: tool tip for the button.

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

[HeaderLeftButton]
public void L1()
{
}

[HeaderLeftButton("<color=brown><icon=star.png/>")]
public void OnClickL2()
{
}

[HeaderButton]
public void R1()
{
    Debug.Log("R1");
}

[HeaderButton("<color=lime><icon=star.png/></color>+1", "Add a star")]
public void StartAdd()
{
    rate = (rate + 1) % 6;
}

[HeaderButton("<color=gray><icon=star.png/></color>-1", "Remove a star")]
public void StartRemove()
{
    rate = (rate - 1 + 6) % 6;
    // Debug.Log("OnClickR2");
}

[Rate(1, 5)] public int rate;
```

[![video](https://github.com/user-attachments/assets/ec0bce22-3359-4aee-b029-f42e68d6ae0f)](https://github.com/user-attachments/assets/d116e764-a537-47b3-a746-29474db8de21)

### `HeaderGhostButton` / `HeaderGhostLeftButton` ###

Draw a button in the component header, without frame and background color.

This is useful for icon buttons.

Method which returns an `IEnumerator` will start a coroutine

Arguments:

*   `string label = null`: label of the button. `null` means using function name. If starts with `$`, then a dynamic label will be created to use a field/property/callback as label. Dynamic label when returning null or empty string will hide the button. Rich Label supported.
*   `string toolTip = null`: tool tip for the button.

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

[HeaderGhostLeftButton("<icon=pencil.png/>")]
public void Edit()
{
}

[HeaderGhostButton("<icon=refresh.png/>", "Play")]
public void Play()
{
}

[HeaderGhostButton("<color=gray><icon=save.png/>", "Pause")]
public void Pause()
{
}

[HeaderGhostButton("<color=gray><icon=trash.png/>", "Resume")]
public void Resume()
{
}
```

![image](https://github.com/user-attachments/assets/fa1d081b-cf71-45be-b78c-92973c0b2a50)

A more complex example of dynamic buttons:

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

private string _editButtonIcon = "<icon=pencil.png/>";
private bool _editing;

[HeaderGhostButton("$" + nameof(_editButtonIcon), "Edit")]
private void StartEdit()
{
    _editing = true;
    _editButtonIcon = "";

    _saveLabel = "<color=brown><icon=save.png/>";
}

[HeaderGhostButton("$" + nameof(_saveLabel), "Save")]
private IEnumerator Click()
{
    _editing = false;
    _saveLabel = "<color=gray><icon=save.png/>";
    foreach (int i in Enumerable.Range(0, 200))
    {
        // Debug.Log($"saving {i}");
        yield return null;
    }
    _saveLabel = "<color=lime><icon=check.png/>";
    foreach (int i in Enumerable.Range(0, 200))
    {
        // Debug.Log($"checked {i}");
        yield return null;
    }
    _saveLabel = "";

    _editButtonIcon = "<icon=pencil.png/>";
}

private string _saveLabel = "";

[EnableIf(nameof(_editing)), OnValueChanged(nameof(OnChanged))] public string nickName;
[EnableIf(nameof(_editing)), OnValueChanged(nameof(OnChanged))] public string password;
[EnableIf(nameof(_editing)), OnValueChanged(nameof(OnChanged))] public int age;

private void OnChanged() => _saveLabel = "<color=lime><icon=save.png/>";
```

[![video](https://github.com/user-attachments/assets/510d5964-fab5-4df8-8681-0b86c833d676)](https://github.com/user-attachments/assets/6720a80c-a8d5-42d8-ba91-503874c68af0)

It works with `ShowInInspector`

```csharp
public interface IMyInterface
{
}

// ... implements...

[OnValueChanged(nameof(ChangeCallback)), ShowInInspector]
public IMyInterface myInterface;

private void ChangeCallback(IMyInterface value)
{
    Debug.Log(value);
}
```

### `HeaderLabel` / `HeaderLeftLabel` ###

Draw a label in the component header. This can be used on a method, property, field, or a Component class.

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

[HeaderLeftLabel("Fixed Text")]
[HeaderLabel]  // dynamic text
public string label;  // also works if it's a private (non-serialized) type
```

![Image](https://github.com/user-attachments/assets/0eb849f3-0325-4799-b41e-af3b5c15d940)

Can be used on a component class:

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

[HeaderLabel("$" + nameof(value))]
[HeaderLeftLabel("dynamic:")]
public class HeaderLabelClassSaExample : MonoBehaviour
{
    public string value;
}
```

![Image](https://github.com/user-attachments/assets/165cdb74-4d44-48ba-8c9f-8a9f6557b1e9)

### `HeaderDraw` / `HeaderLeftDraw` ###

Allow you to manually draw items on the component headers

Parameters:

*   `string groupBy = null`: group the header items virtically by this name. If `null`, it will not share space with anyone.

Signature:

The method must have this signaure:

```csharp
HeaderUsed FuncName(HeaderArea headerArea)
```

`SaintsField.ComponentHeader.HeaderArea` has the following fields:

```csharp
/// <summary>
/// Rect.y for drwaing
/// </summary>
public readonly float Y;
/// <summary>
/// Rect.height for drawing
/// </summary>
public readonly float Height;
/// <summary>
/// the x value where the title (component name) started
/// </summary>
public readonly float TitleStartX;
/// <summary>
/// the x value where the title (component name) ended
/// </summary>
public readonly float TitleEndX;
/// <summary>
/// the x value where the empty space start. You may want to start draw here
/// </summary>
public readonly float SpaceStartX;
/// <summary>
/// the x value where the empty space ends. When drawing from right, you need to backward drawing starts here
/// </summary>
public readonly float SpaceEndX;

/// <summary>
/// The x drawing position. It's recommend to use this as your start drawing point, as SaintsField will
/// change this value accordingly everytime an item is drawn.
/// </summary>
public readonly float GroupStartX;
/// <summary>
/// When using `GroupBy`, you can see the vertical rect which already used by others in this group
/// </summary>
public readonly IReadOnlyList<Rect> GroupUsedRect;

public float TitleWidth => TitleEndX - TitleStartX;
public float SpaceWidth => SpaceEndX - SpaceStartX;

/// <summary>
/// A quick way to make a rect
/// </summary>
/// <param name="x">where to start</param>
/// <param name="width">width of the rect</param>
/// <returns>rect space you want to draw</returns>
public Rect MakeXWidthRect(float x, float width) => new Rect(x, Y, width, Height);
```

After you draw your item, use `return new HeaderUsed(useRect);` to tell the space you've used.

A simple example of progress bar

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

#if UNITY_EDITOR
[HeaderDraw]
private HeaderUsed HeaderDrawRight1G1(HeaderArea headerArea)
{
    // this is drawing from right to left, so we need to backward the rect space
    Rect useRect = new Rect(headerArea.MakeXWidthRect(headerArea.GroupStartX - 100, 100))
    {
        y = headerArea.Y + 2,
        height = headerArea.Height - 4,
    };
    Rect progressRect = new Rect(useRect)
    {
        width = range1 * useRect.width,
    };

    EditorGUI.DrawRect(useRect, Color.gray);
    EditorGUI.DrawRect(progressRect, Color.red);

    return new HeaderUsed(useRect);
}
#endif

[Range(0f, 1f)] public float range1;
```

[![video](https://github.com/user-attachments/assets/f2a08b20-8dde-4fa0-aa5f-c7c402f62c6c)](https://github.com/user-attachments/assets/8f437f21-a4e8-4d8a-9116-090eaef5ac60)

A more complex example:

```csharp
using SaintsField;
using SaintsField.ComponentHeader;

#if UNITY_EDITOR
private bool _started;

[HeaderGhostButton("<icon=play.png/>")]
private IEnumerator BeforeBotton()
{
    _started = true;
    while (_started)
    {
        range1 = (range1 + 0.01f) % 1;
        range2 = (range2 + 0.03f) % 1;
        range3 = (range3 + 0.02f) % 1;
        yield return null;
    }
}

[HeaderDraw("group1")]
private HeaderUsed HeaderDrawRight1G1(HeaderArea headerArea)
{
    Rect useRect = new Rect(headerArea.MakeXWidthRect(headerArea.GroupStartX - 40, 40))
    {
        height = headerArea.Height / 3,
    };
    Rect progressRect = new Rect(useRect)
    {
        width = range1 * useRect.width,
    };

    EditorGUI.DrawRect(useRect, Color.gray);
    EditorGUI.DrawRect(progressRect, Color.red);

    return new HeaderUsed(useRect);
}

[HeaderDraw("group1")]
private HeaderUsed HeaderDrawRight1G2(HeaderArea headerArea)
{
    Rect useRect = new Rect(headerArea.MakeXWidthRect(headerArea.GroupStartX - 40, 40))
    {
        y = headerArea.Y + headerArea.Height / 3,
        height = headerArea.Height / 3,
    };
    Rect progressRect = new Rect(useRect)
    {
        width = range2 * useRect.width,
    };

    EditorGUI.DrawRect(useRect, Color.gray);
    EditorGUI.DrawRect(progressRect, Color.yellow);

    return new HeaderUsed(useRect);
}

[HeaderDraw("group1")]
private HeaderUsed HeaderDrawRight1G3(HeaderArea headerArea)
{
    Rect useRect = new Rect(headerArea.MakeXWidthRect(headerArea.GroupStartX - 40, 40))
    {
        y = headerArea.Y + headerArea.Height / 3 * 2,
        height = headerArea.Height / 3,
    };
    Rect progressRect = new Rect(useRect)
    {
        width = range3 * useRect.width,
    };

    EditorGUI.DrawRect(useRect, Color.gray);
    EditorGUI.DrawRect(progressRect, Color.cyan);

    return new HeaderUsed(useRect);
}

[HeaderGhostButton("<icon=pause.png/>")]
private void AfterBotton()
{
    _started = false;
}
#endif

[Range(0f, 1f)] public float range1;
[Range(0f, 1f)] public float range2;
[Range(0f, 1f)] public float range3;
```

[![video](https://github.com/user-attachments/assets/2eac324f-aadb-47dd-97a2-ff0c563bb906)](https://github.com/user-attachments/assets/23fdafd2-27a8-4412-b56e-43d09989609d)

## Data Types ##

### `SaintsArray`/`SaintsList` ###

Unity does not serialize nested arrays or lists. `SaintsArray` and `SaintsList` are there to help.

The target can also be interface / abstract type.

```csharp
using SaintsField;

// two dimensional array
public SaintsArray<GameObject>[] gameObjects2;
public SaintsArray<SaintsArray<GameObject>> gameObjects2Nest;
// four dimensional array, if you like.
public SaintsArray<SaintsArray<SaintsArray<GameObject>>>[] gameObjects4;
```

![image](https://github.com/TylerTemp/SaintsField/assets/6391063/5c6a5d8d-ec56-45d2-9860-1ecdd6badd3f)

`SaintsArray` implements `IList` with the fixed-size behavior of an array. `SaintsList` implements `IList` and mirrors the common `List` APIs:

```csharp
using SaintsField;

// SaintsArray
GameObject firstGameObject = saintsArrayGo[0];
saintsArrayGo[0] = anotherGameObject;

// SaintsList
saintsListGo.Add(new GameObject());
saintsListGo.RemoveAt(0);
saintsListGo.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
```

These two can be easily converted to array/list:

```csharp
using SaintsField;

// SaintsArray to Array
GameObject[] arrayGo = saintsArrayGo;
// Array to SaintsArray
SaintsArray<GameObject> expSaintsArrayGo = (SaintsArray<GameObject>)arrayGo;

// SaintsList to List
List<GameObject> ListGo = saintsListGo;
// List to SaintsList
SaintsList<GameObject> expSaintsListGo = (SaintsList<GameObject>)ListGo;
```

**SaintsArray** Attribute

This allows you to set search and paging.

*   `bool searchable = true`: make it searchable
*   `int numberOfItemsPerPage = 0`: items per page

```csharp
[SaintsArray(numberOfItemsPerPage: 5)] public SaintsArray<int[]> pagging;
```

![](https://github.com/user-attachments/assets/8fee876d-db0e-40a8-85b4-802f8ca0f2b3)

**Reference Type**

Example of using interface

```csharp
public SaintsArray<IInterface1[]> inters;
```

![](https://github.com/user-attachments/assets/e2002b81-ee55-4e08-991c-c0857f3df4be)

### `SaintsArray2DR<>` ###

Unity does not serialize two-dimensional rectangular arrays (`T[,]`).
Use `SaintsArray2DR<T>` when you need an editable rectangular array on a regular Unity-serialized field.

The inspector draws the value as a grid. Use the `W` and `H` controls to change its column and row counts.

`SaintsArray2DR<T>` converts implicitly to and from `T[,]`.

Use `[SaintsArray2DR]` change settings:
*   `bool transpose`: when true, for `T[a, b]`, use a as height (row) and b as width (col) 

```csharp
using SaintsField;

public SaintsArray2DR<bool> array2Dr;

// reverse x, y direction
[SaintsArray2DR(transpose: true)]
public SaintsArray2DR<bool> array2DrRev;

private void Awake()
{
    bool[,] to2D = array2Dr;  // convert to
    SaintsArray2DR<bool> from2D = array2DrRev;  // convert from
}
```

[![video](https://github.com/user-attachments/assets/de12e6d9-b80e-49b5-a249-a22c275a6c68)](https://github.com/user-attachments/assets/489d6d24-edd2-408e-abc6-887ff2a65f4d)

It works with `ShowInInspector` & `Button`

```csharp
[ShowInInspector]
private bool[,] ShowArray2DSerialized
{
    get => array2DSerialized;
    set => array2DSerialized = value;
}
```

![](https://github.com/user-attachments/assets/b233120c-8219-442e-8b46-1e89abeb54d0)

### `SaintsDictionary<,>` ###

A simple dictionary serialization tool. It allows:

1.  Allow any type of kay/value type as long as `Dictionary<,>` allows
2.  Give a warning for duplicated keys
3.  Allow search for keys & values
4.  Allow paging for large dictionary
5.  Allow inherence to add some custom attributes, especually with auto getters to gain the auto-fulfill ability.

Basic usage:

```csharp
public SaintsDictionary<string, GameObject> genDict;
```

![image](https://github.com/user-attachments/assets/a0d087fd-98ba-4419-82ef-1acf0d0a5243)

Interface is also supported. You can pick a Unity Object or a serializable class/struct for it, just like a normal interface.

```csharp
public SaintsDictionary<string, IInterface1> interfaceDictValue;
// You can also use it as key
public SaintsDictionary<IInterface1, IInterface1> interfaceDict;

// list/array is also supported
public SaintsDictionary<IInterface1, List<IInterface1>> interfaceDictLis;
```

![](https://github.com/user-attachments/assets/3b48b77d-05aa-4b8c-b05f-31d77a680897)

If the type is `abstract`, an `SerializeReference` will be automatically used:

```csharp
[Serializable]
public abstract class BaseC
{
    public string absC;
}

// Derived classes...

public SaintsDictionary<BaseC, BaseC> absDict;
```

![](https://github.com/user-attachments/assets/4d4d996c-8b54-40f8-9cbc-91284217d4ea)

If you want to explicitly use `SerializeReference`, use `KeyAttribute(typeof(SerializeReference))` and `ValueAttribute(typeof(SerializeReference))`
to inject the attribute to key/value:

```csharp
[Serializable]
public class Sub1
{
    public string sub1;
}

[Serializable]
public class Sub2 : Sub1
{
    public string sub2;
}

[KeyAttribute(typeof(SerializeReference))]  // Key will be polymorphism
// [ValueAttribute(typeof(SerializeReference))]  // committed out so value will only be `Sub1` type
public SaintsDictionary<Sub1, Sub1> dymDict;
```

![](https://github.com/user-attachments/assets/58a8632e-033c-44cf-ad5c-64f858552fd6)

You can use `KeyAttribute(type, arguments...)` and `ValueAttribute(type, arguments...)` to add extra attributes to key/value fields.

```csharp
[KeyAttribute(typeof(PropRangeAttribute), 0f, 10f, -1f)]
[ValueAttribute(typeof(ExpandableAttribute))]
[ValueAttribute(typeof(RequiredAttribute))]
public SaintsDictionary<int, SpriteRenderer> valueInject;
```

![](https://github.com/user-attachments/assets/8c8ae6ce-f402-48f1-b280-9bb65293eca5)

You can use config menu to control the behavior of SaintsDictionary. 

However, adding `SaintsDictionary` attribute can change it's default behavior and more controls:

1.  Change keys' label & values' label
2.  Disable the search, if you want
3.  Enable the paging

**Parameters**:

*   `string keyLabel = "Keys"`
*   `string valueLabel = "Values"`
*   `bool searchable = true`: false to disable the search ability
*   `int numberOfItemsPerPage = 0`: items per page. 0 for no paging
*   `bool objectSearch = true`: should it search inside a `ScriptableObject` target? Useful if you have a gaint `ScriptableObject` (like `Timeline`) but you only want to search the name
*   `string keyWidth = null`: key column width. Can be percent like "20%", or pixel like "50" (or "50px"). `null` for auto width.
*   `string valueWidth = null`: value column width. Can be percent like "20%", or pixel like "50" (or "50px"). `null` for auto width.
*   `string extraSearch = null`: allow an custom callback search which can search alone, or search with default search functions

```csharp
using SaintsField;

[SaintsDictionary("Slot", "Enemy", numberOfItemsPerPage: 5)]
public SaintsDictionary<int, GameObject> slotToEnemyPrefab;
```

[![video](https://github.com/user-attachments/assets/c05e0e54-dc74-4a58-b83f-9005a16fdc8d)](https://github.com/user-attachments/assets/886203a6-ed24-4ef2-a254-00f7e0ff14e2)

Using on a general struct/class is supported:

```csharp
using SaintsField;

[Serializable]
public struct MyStruct
{
    public string myStringField;
    public int myIntField;
}


public SaintsDictionary<int, MyStruct> basicType;
```

![image](https://github.com/user-attachments/assets/c2dad54d-bfa6-4c52-acee-e2aa74898d71)

Set init width

```csharp
using SaintsField;

[SaintsDictionary(keyWidth: "30%")] public SaintsDictionary<int, string> keyWidthControl;
[SaintsDictionary(valueWidth: "120px")] public SaintsDictionary<int, string> valueWidthControl;
```

![](https://github.com/user-attachments/assets/8ef121c0-9762-49ad-915b-cf83e1ef79f9)

You can use a custom search. This is helpful if the target is a gaint `ScriptableObject` and you want the search to be limited to certain fields.

```csharp
[SaintsDictionary(extraSearch: nameof(DictSearch))]
public SaintsDictionary<int, ScriptableObject> p;

private bool DictSearch(KeyValuePair<int, ScriptableObject> pair, IReadOnlyList<ListSearchToken> keyTokens,
    IReadOnlyList<ListSearchToken> valueTokens)
{
    bool keyFound = RuntimeUtil.SimpleSearch($"{pair.Key}", keyTokens);
    bool valueFound = RuntimeUtil.SimpleSearch(pair.Value?.name ?? "", valueTokens)  // search name
        || RuntimeUtil.SimpleSearch((pair.Value as Scriptable)?.noLabel ?? "", valueTokens);  // search `noLabel` field

    return keyFound && valueFound;
}
```

![custom search example](https://github.com/user-attachments/assets/bbc38fec-b801-41cb-835a-eea20420e55b)

`[SaintsDictionary]` can work with `[ShowInInspector]`

```csharp
[ShowInInspector, SaintsDictionary(numberOfItemsPerPage: 5)]
private Dictionary<int, string> FullFeature
{
    get => _plainDict;
    set => _plainDict = value;
}
```

![](https://github.com/user-attachments/assets/f2a71a7c-57be-4745-b519-fb196ab7af22)

### `SaintsInterface<>` ###

`SaintsInterface` is a simple tool to serialize a `UnityEngine.Object` (usually your script component) or a serializable struct/class with a required interface.

You can access the interface with the `.I` field, actual unity object with `.V` field, and actual serializable class/struct with `.VRef` field.

> [!TIP]
> This will requires you to use `.I` to access the interface.
> You may want to see [Extended Serialization](https://saintsfield.comes.today/extended-serialization) to directly serialize a `interface` type.


It provides a drawer to let you only select the object that implements the interface.

You can toggle the button at left to toggle either you want an unity instance (object, prefab, scriptableObject etc) or a serializable class/struct.

```csharp
using SaintsField;

[Serializable]
private struct NorStructInterface1 : IInterface1
{
    public int common;
    public string structString;
}

[Serializable]
private struct NorClassInterface1 : IInterface1
{
    public int common;
    public string classString;
}

public SaintsInterface<IInterface1> myInter1;

private void Awake()
{
    Debug.Log(myInter1.I);  // the actual interface
}
```

Result of unity object:

![image](https://github.com/user-attachments/assets/34d0ef6f-e3e9-4217-b309-3d4da5b80f1e)

Result of serializable class/struct:

![image](https://github.com/user-attachments/assets/43e729ab-9404-41af-b4a1-f0643b0f2c86)

This component is inspired by [Serialize Interfaces!](https://assetstore.unity.com/packages/tools/utilities/serialize-interfaces-187505) and [Unity3D-SerializableInterface](https://github.com/Thundernerd/Unity3D-SerializableInterface), please go give them a star!

Compared to [Serialize Interfaces!](https://assetstore.unity.com/packages/tools/utilities/serialize-interfaces-187505), this version has several differences:

*   It supports UI Toolkit too.
*   Many SaintsField attributes can work together with this one, especially these auto getters, validators etc.

### `SaintsHashSet<>` / `ReferenceHashSet<>` ###

A serializable `HashSet<>` for serializable type, `SerializedReference` type & interface type. Duplicated element will have a warning color.

If the type is an interface or an abstract class, the polymorphism picker will be used.

You can use `SaintsHashSet` attribute to control paging & searching

Parameters:

*   `bool searchable = true`: `false` to disable the search function
*   `int numberOfItemsPerPage = 0`: how many items per page. `0` for no paging

```csharp
public SaintsHashSet<string> stringHashSet;  // default

[SaintsHashSet(numberOfItemsPerPage: 5)]  // paging control
public SaintsHashSet<int> integerHashSet = new SaintsHashSet<int>
{
    1, 2, 3, 4, 5, 6, 7, 8, 9, 0,
};

public interface IReference
{
    string Name { get; }
}

// ... implement of IReference omited here

public SaintsHashSet<IReference> refHashSet;
```

[![video](https://github.com/user-attachments/assets/0ff1ce5a-6432-4aba-bfda-d71f5f56a54f)](https://github.com/user-attachments/assets/8e01cb94-b8bb-49fb-ac58-384ec3c9c2a4)

Example of using on interface where you can pick either Unity Object or serializable class/struct:

![](https://github.com/user-attachments/assets/118de19e-1751-4da1-a74f-a0e14f1773f3)

`ReferenceHashSet` is used if you want to pick a polymorphism type (while the type itself is not abstract)

```csharp
[Serializable]
public class Sub1 : BaseC
{
    public string sub1;
}

[Serializable]
public class Sub2 : Sub1
{
    public string sub2;
}

// SaintsHashSet will treat it as a serializable type
public SaintsHashSet<Sub1> noPolymorphism;
// ReferenceHashSet will treat it as a reference type, allows you to pick polymorphism types
public ReferenceHashSet<Sub1> polymorphism;
```

![](https://github.com/user-attachments/assets/46ec96a6-bd11-447e-bb16-85f1b99deec8)

### `SaintsDecimal` ###

A serializable `decimal` type

```csharp
public SaintsDecimal saintsDecimal;

// implicit converting supported
decimal convertToDecimal = saintsDecimal;
decimal add = decimal.One + saintsDecimal;
```

![](https://github.com/user-attachments/assets/ffa7dd1a-e048-446f-b079-7f01b42c7aae)

**Unit**

`SaintsDecimal` supports `Unit`, allowing the inspector to edit the value in a different unit without changing the unit used for serialization.

```csharp
// Serialized in meters and displayed in centimeters.
[Unit(EUnit.Meter, EUnit.Centimeter)]
public SaintsDecimal preciseDistanceInMeters = new SaintsDecimal(1.2345m);
```

### `TypeReference` ###

Serialize a `System.Type`

> [!WARNING]
> This function saves the target's domain and type name. Which means if you change the name, the data will be lost.
> Carefully think about it before using it.

By default, it searchs the current assembly and referenced assembly and shows all visible (public) types.

You can add an extra `[TypeReference]` to control the behavior.

**Parameters**:

*   `EType eType = EType.Current`: Options. See below
*   `Type[] superTypes = null`: A list of type/interface, the option list types are inhirent from these types. The type in the list is also included in list.
*   `string[] onlyAssemblies = null`: only use these assembly names
*   `string[] extraAssemblies = null`: extrally add these assemblies to the result lists
*   `string defultSearch = ""`: input a default search string when opening up the popup

EType:

```csharp
[Flags]
public enum EType
{
    /// <summary>
    /// Current assembly
    /// </summary>
    CurrentOnly = 1,
    /// <summary>
    ///  Current referenced assemblies.
    /// </summary>
    CurrentReferenced = 1 << 1,

    /// <summary>
    /// Current & referenced assemblies.
    /// </summary>
    Current = CurrentOnly | CurrentReferenced,

    /// <summary>
    /// Include "mscorlib" assembly.
    /// </summary>
    MsCorLib = 1 << 2,
    /// <summary>
    /// Include "System" assembly.
    /// </summary>
    System = 1 << 3,
    /// <summary>
    /// Include "System.Core" assembly.
    /// </summary>
    SystemCore = 1 << 4,
    /// <summary>
    /// Anything except "mscorlib", "System", "System.Core" assemblies.
    /// </summary>
    NonEssential = 1 << 5,
    /// <summary>
    /// All assemblies.
    /// </summary>
    AllAssembly = MsCorLib | System | SystemCore | NonEssential,

    /// <summary>
    /// Allow non-public types.
    /// </summary>
    AllowInternal = 1 << 6,
}
```

Please note: if you have many type options, the big dropdown list will be SLOW.

Example:

```csharp
using SaintsField;

// default using current & referenced assembly
public TypeReference typeReference;

// current assembly, and group it
[TypeReference(EType.CurrentOnly | EType.GroupAssmbly)]
[BelowButton(nameof(TestCreate))]
public TypeReference typeReference2;

private void TestCreate(TypeReference tr)
{
    // you can also use `tr.Type`
    object t = Activator.CreateInstance(tr);
    Debug.Log(t);
}

// all assembly with non-public types, and group it
[TypeReference(EType.AllAssembly | EType.AllowInternal)]
public TypeReference typeReference3;

public interface IMyTypeRef {}
private struct MyTypeStruct: IMyTypeRef{}
private class MyTypeClass : IMyTypeRef{}

// Only types that implement IMyTypeRef
[TypeReference(EType.AllAssembly | EType.AllowInternal, superTypes: new[]{typeof(IMyTypeRef)})]
public TypeReference typeReferenceOf;
```

![](https://github.com/user-attachments/assets/74d4cdf5-bc4b-49a9-b6ed-b6f0bec021a9)

This feature is heavily inspired by [ClassTypeReference-for-Unity](https://github.com/SolidAlloy/ClassTypeReference-for-Unity), please go give them a star!

### `SaintsEvent` ###

> [!CAUTION]
> `com.unity.serialization` has now been [marked as deprecated](https://discussions.unity.com/t/coreclr-scripting-and-serialization-update-june-2026/1723299) by Unity. 
> This feature may get breaking changes in feature release

`SaintsEvent` is an alternative to Unity's `UnityEvent`. It's inspired by [UltEvents](https://assetstore.unity.com/packages/tools/gui/ultevents-111307) & [ExtEvents](https://github.com/SolidAlloy/ExtEvents)

You need to install [Unity Serialization](https://docs.unity3d.com/Packages/com.unity.serialization@3.1/manual/index.html) to use this type.

Features:

*   Support any serializable parameter type (Unity Object or Non Unity Object)
*   Support up to 4 serialized parameters (UnityEvent: 0-1)
*   Support static method (UnityEvent: Only Unity Object's instance method)
*   Support non-public methods (UnityEvent: Only public methods)

Here are some features that is supported by other plugins:

*   Chained call (use one callback's result as another one's input) is not supported and will not be added, while `UltEvents` does
*   Renamed type is partly supported. If a renamed type is a `MonoBehavior`, then rename works as expected. However, `ExtEvent` will try to find a general type's rename
*   Implicit conversions for arguments is not supported, while `ExtEvents` does
*   Performance optimization is limited to first-time cache, while `ExtEvents` using code generator to make the runtime much more fast. So in general, speed comparison is (fast to slow) `UnityEvent` - `ExtEvent` - `SaintsEvent` - `UltEvent`

> [!WARNING]
> This component is quite heavy and might not be stable for using (compare to others), and I understand a callback can be very wildly used in project.
> To avoid breaking changes, you may consider using it after some iteration of this component so it'll be more stable to use.

**Basics**:

```csharp
using SaintsField.Events;

public SaintsEvent sEvent;
```

![image](https://github.com/user-attachments/assets/7a5b87b2-a999-494f-9795-d38bbed6fca1)

Here, `+s` to add a static callback, `+i` for an instance's callback, `-` to remove a callback.

`R` is a switch to change to `Off`, `Editor & Runtime` or `Runtime Only`, which is the same as `UnityEvent`.

![image](https://github.com/user-attachments/assets/4104704b-a323-4e1a-9a2d-7b0df2099576)

`S` is a switch to change mode between "static callback" and "instance callback".

Then, the object picker is to decide which type you want to limit:

*   For static callback, it'll use the object's type you pick here. use `None` if your target is not any Unity Object (e.g. just a helper class)
*   For instance callback, it'll use the object as the instance

The next dropdown is depending on the mode:

*   For static mode with no target, you need to select a type

    ![](https://github.com/user-attachments/assets/885fee95-b7ef-476d-9aa1-1ad8a86eeab4)
*   For static mode with target, or instance mode, you need to select a component on that target

    ![](https://github.com/user-attachments/assets/4da3a5c2-76e4-4ad9-89f6-a42fbc258705)

The dropdown below is where you pick your actual callback:

![](https://github.com/user-attachments/assets/815ba613-dcd1-45de-9273-daa5061bf392)

Finally, if your function has parameters, you need to check how each parameter is processed. Lets using another example:

```csharp
using SaintsField.Events;

public class MyClass
{
    public int N;
    public override string ToString()
    {
        return $"<MyClass N={N}/>";
    }
}

public SaintsEvent<MyClass, int, string> withName;

public void Callback(MyClass d, string s, int i = -1)
{
    Debug.Log($"Callback: i={i}, s={s}, d={d}");
}
```

![](https://github.com/user-attachments/assets/458e891a-5381-49d4-b2f4-ec1f40a63c71)

In the picture
*   `S` is serialized, which allows you to pick a subclass (if any) and fill public fields.
*   `D` is dynamic, which allows you to bind its value to the event's value. In this example, it's binded to `T2 (string)` in `SaintsEvent<MyClass, int, string>`
*   `X` is default, which uses function parameter's default value. In this example, `int i = -1`, so use `-1`

**Runtime**

In runtime, you can use `SaintsEvent.Invoke()`, `SaintsEvent.AddListener(callback)` and `SaintsEvent.RemoveListener(callback)`, `SaintsEvent.RemoveAllListeners()` just like `UnityEvent`.

**Config**

For a better naming, use `SaintsEventArgs` to rename the event generic parameters.

```csharp
using SaintsField.Events;

[SaintsEventArgs("Custom", "Number", "Text")]
public SaintsEvent<MyClass, int, string> withName;
```

![](https://github.com/user-attachments/assets/7826c5a6-8173-4dc0-a634-1707557fd0ac)

For static mode, you can also use `TypeReference` to filter the types you want.

```csharp
using SaintsField;
using SaintsField.Events;

[TypeReference(onlyAssemblies: new []{"mscorlib"})]  // we only want types from mscorlib
public SaintsEvent sEvent;

[TypeReference(EType.CurrentOnly)]  // we only want types from current assembly
public SaintsEvent sEvent2;
```

### `SceneReference` ###

Serialize scene asset GUID, and then visit the path & index of the scene

It'll give error & fixing button if the selected scene is not in build list or is disabled.

```csharp
using SaintsField;

public SceneReference sceneRef;

private void Load()
{
    SceneManager.LoadScene(sceneRef);  // load by scene path (name)
    SceneManager.LoadScene(sceneRef.index);  // load by scene index
}
```

![](https://github.com/user-attachments/assets/1691d670-7716-4acd-840a-7d2a8dfcce99)

## Addressable ##

### Overview ###

These tools are for [Unity Addressable](https://docs.unity3d.com/Packages/com.unity.addressables@latest). It's there only if you have `Addressable` installed.

Namespace: `SaintsField.Addressable`

If you encounter issue because of version incompatible with your installation, you can add a macro `SAINTSFIELD_ADDRESSABLE_DISABLE` to disable this component (See "Add a Macro" section for more information)

### `AddressableLabel` ###

A picker to select an addressable label.

*   Allow Multiple: No

```csharp
using SaintsField.Addressable;

[AddressableLabel]
public string addressableLabel;
```

![addressable_label](https://github.com/user-attachments/assets/55122753-7247-42a1-8743-ffec6e60e6ef)

### `AddressableAddress` ###

A picker to select an addressable address (key).

*   `string group = null` the Addressable group name. `null` for all groups
*   `params string[] orLabels` the addressable label names to filter. Only `entries` with this label will be shown. `null` for no filter.

    If it requires multiple labels, use `A && B`, then only entries with both labels will be shown.

    If it requires any of the labels, just pass them separately, then entries with either label will be shown. For example, pass `"A && B", "C"` will show entries with both `A` and `B` label, or with `C` label.

*   Allow Multiple: No

```csharp
using SaintsField.Addressable;

[AddressableAddress]  // from all group
public string address;

[AddressableAddress("Packed Assets")]  // from this group
public string addressInGroup;

[AddressableAddress(null, "Label1", "Label2")]  // either has label `Label1` or `Label2`
public string addressLabel1Or2;

// must have both label `default` and `Label1`
// or have both label `default` and `Label2`
[AddressableAddress(null, "default && Label1", "default && Label2")]
public string addressLabelAnd;
```

![addressable_address](https://github.com/TylerTemp/SaintsField/assets/6391063/5646af00-c167-4131-be06-7e0b8e9b102e)

### `AddressableResource` ###

A simple inline editor for `AssetReference` field.

This tool allows you to add/edit/delete an addressable asset's address, label, and group, without opening the `Addressable` window.

*   Allow Multiple: No

```csharp
[AddressableResource]
public AssetReferenceSprite spriteRef;
```

[![video](https://github.com/user-attachments/assets/7cd6d490-6551-4a51-b1e8-0fbff41ac519)](https://github.com/user-attachments/assets/48601cc1-85c5-487f-b87e-94531517f849)

### `AddressableScene` ###

A picker to select an addressable scene into a string field.

**Parameters**:

*   `string group = null`: the Addressable group name. `null` for all groups
*   `params string[] orLabels`: the addressable label names to filter. Only `entries` with this label will be shown. `null` for no filter.

    If it requires multiple labels, use `A && B`, then only entries with both labels will be shown.

    If it requires any of the labels, just pass them separately, then entries with either label will be shown. For example, pass `"A && B", "C"` will show entries with both `A` and `B` label, or with `C` label.

```csharp
[AddressableScene] public string sceneKey;
// only use scenes from `Scenes` group
// with label `Battle`, or `Profile`
[AddressableScene("Scenes", "Battle", "Profile")] public string sceneKeySep;
```

![](https://github.com/user-attachments/assets/98702d20-4328-429b-b334-ef3f2199744c)

### `AddressableSubAssetRequired` ###

Validate if a sub-asset is signed in type like `Addressable.AssetReferenceSprite`

```csharp
[AddressableSubAssetRequired] public AssetReferenceSprite sprite2;
[AddressableSubAssetRequired("Please pick a sub asset", EMessageType.Warning)] public AssetReferenceSprite sprite3;
```

## AI Navigation ##

### Overview ###

These tools are for [Unity AI Navigation](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/) (`NavMesh`). It's there only if you have `AI Navigation` installed.

Namespace: `SaintsField.AiNavigation`

Adding marco `SAINTSFIELD_AI_NAVIGATION_DISABLED` to disable this component. (See "Add a Macro" section for more information)

### `NavMeshAreaMask` ###

Select `NavMesh` area bit mask for an integer field. (So the integer value can be used in `SamplePathPosition`)

*   Allow Multiple: No

```csharp
using SaintsField.AiNavigation;

[NavMeshAreaMask]
public int areaMask;
```

![nav_mesh_area_mask](https://github.com/TylerTemp/SaintsField/assets/6391063/acbd016b-6001-4440-86b6-e3278216bdde)

### `NavMeshArea` ###

Select a `NavMesh` area for a string or an interger field.

*   `bool isMask=true` if true, it'll use the bit mask, otherwise, it'll use the area value. Has no effect if the field is a string.
*   `string groupBy = ""` for error message grouping

*   Allow Multiple: No

```csharp
using SaintsField.AiNavigation;

[NavMeshArea]  // then you can use `areaSingleMask1 | areaSingleMask2` to get multiple masks
public int areaSingleMask;

[NavMeshArea(false)]  // then you can use `1 << areaValue` to get areaSingleMask
public int areaValue;

[NavMeshArea]  // then you can use `NavMesh.GetAreaFromName(areaName)` to get areaValue
public int areaName;

[NavMeshArea] public string areaNameString;  // sting name
```

![nav_mesh_area](https://github.com/TylerTemp/SaintsField/assets/6391063/41da521c-df9e-45a0-aea6-ff1a139a5ff1)

## Spine ##

### Overview ###

[`Spine`](http://en.esotericsoftware.com/spine-in-depth) has [Unity Attributes](http://en.esotericsoftware.com/spine-unity) like `SpineAnimation`,
but it has some limit, e.g. it can not be used on string, it can not report an error if the target is changed, mismatch with skeleton or missing etc.

`SainsField`'s spine attributes allow more robust references:
1.  Check reference when possible
2.  Supported by `Auto Validator` tool, with searching supported
3.  Unity's default right click context menu works as expected

These tools are there only if you have `Spine` installed.

Namespace: `SaintsField.Spine`

### `SpineAnimationPicker` ###

Pick a spine animation from a spine skeleton renderer, to a string field or a `AnimationReferenceAsset` field.

**Parameters**

*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

// get on current target
[SpineAnimationPicker] private string animationName;

// get from other field or callback
public SkeletonAnimation _spine;
[SpineAnimationPicker(nameof(_spine))] private AnimationReferenceAsset animationRef;
```

[![video](https://github.com/user-attachments/assets/16c41cfe-3b27-474b-a0c0-40fad4a12c39)](https://github.com/user-attachments/assets/a26a2417-5b22-4a03-b17c-bd1883c65de2)

### `SpineSkinPicker` ###

Pick a spine skin from a spine skeleton renderer, into a string field.

**Parameters**

*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

// get on current target
[SpineSkinPicker] private string skinName;

// get from other field or callback
public SkeletonAnimation _spine;
[SpineSkinPicker(nameof(_spine))] private string skinNameFromTarget;
```

![spine_skin](https://github.com/user-attachments/assets/d5832ffb-ebc1-4482-897b-6126998db285)

### `SpineSlotPicker` ###

Pick a spine slot from a spine skeleton renderer, into a string field.

**Parameters**

*   `bool containsBoundingBoxes = false`: Disables popup results that don't contain bounding box attachments when true.
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

// get on current target
[SpineSlotPicker] private string slotName;

// get from other field or callback
public SkeletonAnimation _spine;
[SpineSlotPicker(nameof(_spine))] private string slotNameFromTarget;
```

![](https://github.com/user-attachments/assets/a7d280c1-76c1-49ca-bc63-be97dc7fbc70)

### `SpineAttachmentPicker` ###

Pick a spine attachment from a spine skeleton - skin - slot, into a string field.

**Parameters**

*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.
*   `string skinTarget = null`: If specified, a locally scoped field with the name supplied by in `skinTarget` will be used to limit the popup results to entries of the named skin
*   `string slotTarget = null`: If specified, a locally scoped field with the name supplied by in `slotTarget` will be used to limit the popup results to children of a named slot
*   `bool currentSkinOnly = true`: Filters results to only include the current Skin. Only valid when a `SkeletonRenderer` is the data source.
*   `bool returnAttachmentPath = false`: Returns a fully qualified path for an Attachment in the format "Skin/Slot/AttachmentName". This path format is only used by the SpineAttachment helper methods like `SpineAttachment.GetAttachment` and `.GetHierarchy`. Do not use full path anywhere else in Spine's system
*   `bool placeholdersOnly = false`: Filters results to exclude attachments that are not children of Skin Placeholders
*   `bool sepAsSub = true`: do not seperate as sub items in the picker.

```csharp
using SaintsField.Spine;

// get on current target
[SpineAttachmentPicker] private string spineAttachmentCurrent;

// get from other field or callback
public SkeletonAnimation _spine;
[SpineAttachmentPicker(nameof(_spine))] private string spineAttachment;
```

![image](https://github.com/user-attachments/assets/2d05f473-5789-482d-8d63-69ec2c732bce)

### `SpineBonePicker` ###

Alternative to `[SpineBone]`, allows searching and supports auto validator.

**Parameters**
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;
[SpineBonePicker] public string spineBonePicker;
[SpineBonePicker(nameof(_spine))] public string spineBonePicker;
```

![](https://github.com/user-attachments/assets/b7a2f6c6-c770-4808-97e0-52ad532aff5f)

### `SpineEventPicker` ###

Alternative to `[SpineEvent]`, allows searching and supports auto validator.

**Parameters**
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

[SpineEventPicker] public string spineEventPicker;
[SpineEventPicker(nameof(_spine))] public string spineEventPicker;
```

![](https://github.com/user-attachments/assets/2963992c-1f00-4ee2-9112-2fcea86a9285)

### `SpineIkConstraintPicker` ###

Alternative to `[SpineIkConstraint]`, allows searching and supports auto validator.

**Parameters**
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

[SpineIkConstraintPicker] public string spineIKConstraintPicker;
[SpineIkConstraintPicker(nameof(_spine))] public string spineIKConstraintPicker;
```

![](https://github.com/user-attachments/assets/49545eff-6503-4fb3-86d7-3cbb1c21c858)

### `SpinePathConstraintPicker` ###

Alternative to `[SpinePathConstraint]`, allows searching and supports auto validator.

**Parameters**
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

[SpinePathConstraintPicker] public string spinePackConstraintPicker;
[SpinePathConstraintPicker(nameof(_spine))] public string spinePackConstraintPicker;
```

![](https://github.com/user-attachments/assets/4127d66c-0cd2-4a81-b8e4-e4b1fb70c46d)

### `SpineTransformConstraintPicker` ###

Alternative to `[SpineTransformConstraint]`, allows searching and supports auto validator.

**Parameters**
*   `string skeletonTarget = null`: the target, either be a `SkeletonData`, `SkeletonRenderer`, or component/gameObject with `SkeletonRenderer` attached.
    Use `GetComponent<SkeletonRenderer>()` to the current object if null.

```csharp
using SaintsField.Spine;

[SpineTransformConstraintPicker] public string spineTransformConstraintPicker;
[SpineTransformConstraintPicker(nameof(_spine))] public string spineTransformConstraintPicker;
```

![](https://github.com/user-attachments/assets/2f77d481-4cb3-416d-9058-faea0ef5d334)

## DOTween ##

### `DOTweenPlay` ###

> [!IMPORTANT]
> Enable `SaintsEditor` before using

> [!IMPORTANT]
> Use "Tools" - "Saints Field" - "Enable DOTween Support" to enable this function

A method decorator to play a `DOTween` animation returned by the method.

The method need to return a `Tween` or a `Sequence` (`Sequence` is actually also a `tween`).

Parameters:

*   `[Optional] string label = null` the label of the button. Use method name if null. Rich label not supported.
*   `ETweenStop stopAction = ETweenStop.Rewind` the action after the tween is finished or killed. Options are:
    *   `None`: do nothing
    *   `Complete`: complete the tween. This only works if the tween get killed
    *   `Rewind`: rewind to the start state

```csharp
// Please ensure you already have SaintsEditor enabled in your project before trying this example
using SaintsField.Playa;
using SaintsField;

[GetComponent]
public SpriteRenderer spriteRenderer;

[DOTweenPlay]
private Sequence PlayColor()
{
    return DOTween.Sequence()
        .Append(spriteRenderer.DOColor(Color.red, 1f))
        .Append(spriteRenderer.DOColor(Color.green, 1f))
        .Append(spriteRenderer.DOColor(Color.blue, 1f))
        .SetLoops(-1);  // Yes you can make it a loop
}

[DOTweenPlay("Position")]
private Sequence PlayTween2()
{
    return DOTween.Sequence()
        .Append(spriteRenderer.transform.DOMove(Vector3.up, 1f))
        .Append(spriteRenderer.transform.DOMove(Vector3.right, 1f))
        .Append(spriteRenderer.transform.DOMove(Vector3.down, 1f))
        .Append(spriteRenderer.transform.DOMove(Vector3.left, 1f))
        .Append(spriteRenderer.transform.DOMove(Vector3.zero, 1f))
    ;
}
```

The first row is global control. Stop it there will stop all preview.

The check of each row means autoplay when you click the start in the global control.

[![video](https://github.com/TylerTemp/SaintsField/assets/6391063/d9479943-b254-4819-af91-c390a9fb2268)](https://github.com/TylerTemp/SaintsField/assets/6391063/34f36f5d-6697-4b68-9773-ce37672b850c)

## Wwise ##

### Overview ###

> [!TIP]
> Wwise 2025 in Unity only set the 2024 marco. Please manually set a `WWISE_2025_OR_LATER` so SaintsField can switch to the new API.

Wwise itself already has very nice drawer. SaintsField only provide some utility to make it easier to use.

Please use `Tools` - `Saints Field` - `Enable Wwise Support` or add marco `SAINTSFIELD_WWISE` to enable it.

### `GetWwise` ###

Like the auto getters, this can auto-sign a wwise object (a state, a switch, a soundBank etc.) to a field.

```csharp
using SaintsField.Wwise;

[GetWwise("BGM*")]  // Get a soundBank starts with `BGM`
public Bank bank;

[GetWwise("*BGM*")]  // Get all events contains `BGM`
public Event[] events;

[GetWwise]  // Get the first rtpc found
public RTPC rtpc;

[GetWwise("*/BGM/Stop*")]  // Get events that's under any work unit, under BGM folder, and starts with `Stop`
public Event stopEvents;
```

![image](https://github.com/user-attachments/assets/72007c35-a0f5-4c66-bc29-803947b4d74a)

## I2 Localization ##

### Overview ###

Tools for [I2 Localization](https://inter-illusion.com/tools/i2-localization). Enable it in `Tools` - `Saints Field` - `Enable I2 Localization Support`

NameSpace: `SaintsField.I2Loc`

### `LocalizedStringPicker` ###

Pick a term from `I2 Localization` to a string field or a `LocalizedString` field. Support search so you don't need to deal with I2's default painful picker.

```csharp
using SaintsField.I2Loc;

[LocalizedStringPicker] public LocalizedString displayNameTerm;
[LocalizedStringPicker] public string descriptionTerm;
```

## SaintsEditor ##

### Overview ###

`SaintsEditor` is a `UnityEditor.Editor` level component, which gives:

1.  All attributes that requires `SaintsEditor` to be enabled
2.  Auto kick-in sub-editor. A serializable class/struct now automatically use `SaintsRow` (`SaintsEditor`) to allow many attributes works
3.  Auto kick-in drawer. Unity by default loading attribute from top to buttom, left to right. If you write `[Range(0, 100), OnValueChanged]` by default won't work because `Range` (Unity attribute) won't fallback.
    `SaintsEdtior` will handle the order to make `OnValueChanged` (SaintsField attributes) to work with `Range` (other attributes)

Namespace: `SaintsField.Playa`

Please note, any `Editor` level component can not work together with each other (it will not cause trouble, but only one will actually work). Which means, `OdinInspector`, `NaughtyAttributes`, `EditorAttributes`, `SaintsEditor` can not work together.

### Setup ###

`Edit` - `Project Settings` - `SaintsField`

If you want to do it manually, check [ApplySaintsEditor.cs](https://github.com/TylerTemp/SaintsField/blob/master/Editor/Playa/ApplySaintsEditor.cs) for more information

### Inherent ###

You need to inherent `SaintsField.Editor.SaintsEditor`:


```csharp
[CustomEditor(typeof(MyMonoBehavior))]
public class LabelTestEditor : SaintsField.Editor.SaintsEditor  // <-- Use this
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();

        root.Add(base.CreateInspectorGUI());  // fill the default fields

        // If you want to use IMGUI, put it inside IMGUIContainer
        root.Add(new IMGUIContainer(() =>
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.TextField("IMGUI Text Field");
                GUILayout.Button("IMGUI Button");
            }
        }));

        return root;
    }
}
```

### Extend ###

> [!WARNING]
> Some APIs might get changed in the future

You can use `AbsRenderer` to control how each field is rendered.

Example type:

```csharp
public class MyMonoWithCustom : MonoBehaviour
{
    public string myString;

    public bool toggle;
    public string input;

    public int myInt;
}
```

Now let's make a toggleable input

```csharp
using System.Collections.Generic;
using SaintsField.Editor.Playa;
using SaintsField.Editor.Playa.Renderer.BaseRenderer;
using UnityEditor;
using UnityEngine.UIElements;

[CustomEditor(typeof(MyMonoWithCustom), true)]
public class MyMonoWithCustomEditor : SaintsField.Editor.SaintsEditor
{
    public override IEnumerable<IReadOnlyList<SaintsFieldWithRenderer>> MakeRenderer(
        SerializedObject so, SaintsFieldWithInfo fieldWithInfo)
    {
        if (fieldWithInfo.FieldInfo?.Name == nameof(MyMonoWithCustom.toggle))
        {
            yield break;  // returns nothing to show nothing
        }

        if (fieldWithInfo.FieldInfo?.Name == nameof(MyMonoWithCustom.input))
        {
            yield return WrapAroundSaintsRenderer(
                new[] { new ToggleInputRenderer(so, fieldWithInfo) }, so, fieldWithInfo);
            yield break;
        }

        // default rendering
        foreach (IReadOnlyList<SaintsFieldWithRenderer> defaultRenderer in base.MakeRenderer(so, fieldWithInfo))
        {
            yield return defaultRenderer;
        }
    }
}

public class ToggleInputRenderer: AbsRenderer
{
    private readonly SerializedObject _serializedObject;
    public ToggleInputRenderer(SerializedObject serializedObject, SaintsFieldWithInfo fieldWithInfo) : base(serializedObject, fieldWithInfo)
    {
        _serializedObject = serializedObject;
    }

    public override void OnDestroy()
    {
    }

    public override void OnSearchField(string searchString)
    {
    }

    protected override void RenderTargetIMGUI(float width, PreCheckResult preCheckResult)
    {
    }

    protected override float GetFieldHeightIMGUI(float width, PreCheckResult preCheckResult)
    {
        return 0;
    }

    protected override void RenderPositionTargetIMGUI(Rect position, PreCheckResult preCheckResult)
    {
    }

    protected override (VisualElement target, bool needUpdate) CreateTargetUIToolkit(VisualElement container)
    {
        VisualElement root = new VisualElement
        {
            style =
            {
                flexDirection = FlexDirection.Row,
            },
        };

        Toggle toggle = new Toggle("Input")
        {
            bindingPath = _serializedObject.FindProperty("toggle").propertyPath,
        };
        toggle.AddToClassList(Toggle.alignedFieldUssClassName);
        root.Add(toggle);

        TextField input = new TextField
        {
            bindingPath = _serializedObject.FindProperty("input").propertyPath,
            style =
            {
                flexGrow = 1,
                flexShrink = 1,
            },
        };
        root.Add(input);

        return (root, true);
    }

    protected override PreCheckResult OnUpdateUIToolKit(VisualElement root)
    {
        // If needUpdate=true, this function is called every 0.1s. You can do some ticking update here.
        TextField textField = root.Q<TextField>();
        textField.SetEnabled(_serializedObject.FindProperty("toggle").boolValue);

        // return the required value
        return base.OnUpdateUIToolKit(root);
    }
}
```

`WrapAroundSaintsRenderer` means the supplied renderers handle the target field. Saints Field keeps the
field's other attributes in their declared order and does not create its default target renderer. Put multiple
custom renderers in the same array when they jointly render one target field. `yield break` hides the whole
member, including its surrounding renderers. Delegate to `base.MakeRenderer` to keep the complete default
behavior.

[![video](https://github.com/user-attachments/assets/922d2cf8-267f-4c9c-b30e-c77fb4ed6675)](https://github.com/user-attachments/assets/6feb2f62-6396-4347-87ec-686874524a3a)

### Integrate ###

You can integrate `SaintsEditor` with other editors.

```csharp
public class MyEditorCore: SaintsEditorCore
{
    public MyEditorCore(UnityEditor.Editor editor, bool editorShowMonoScript) : base(editor, editorShowMonoScript)
    {
    }

    public override IEnumerable<IReadOnlyList<SaintsFieldWithRenderer>> MakeRenderer(SerializedObject so, SaintsFieldWithInfo fieldWithInfo)
    {
        if(fieldWithInfo.FieldInfo?.Name == "...")  // skip a field
        {
            return Array.Empty<IReadOnlyList<SaintsFieldWithRenderer>>();
        }
        if(fieldWithInfo.PlayaAttributes?.Any(each => each is ShowInInspectorAttribute || each is ButtonAttribute))  // render ShowInInspector/Button
        {
            return base.MakeRenderer(so, fieldWithInfo);
        }
        // Otherwise, do not render it
        return Array.Empty<IReadOnlyList<SaintsFieldWithRenderer>>();
    }
}
```

Then, in your editor script:

```csharp
[CustomEditor(typeof(MyTargetType), true)]
public class IntegerateSaintsEditor: MyEditor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        root.Bind(serializedObject);

        root.Add(base.CreateInspectorGUI());  // Fill with default behavior
        root.Add(new MyEditorCore(this).CreateInspectorGUI());  // Fill with SaintsEditor
        return root;
    }
}
```

### `Animator` ###

Animator State & Animator SubStateMachine uses IMGUI to render. Even if you enabled SaintsEditor, the `StateMachineBehaviour` will display incorrectly for some SaintsField attribute (because IMGUI still have some problem in rendering).

Please read [SaintsFieldAnimatorEditorHijack](https://github.com/TylerTemp/SaintsFieldAnimatorEditorHijack) to hijack Unity's default drawer to UI Toolkit's implement.

> [!WARNING] 
> This feature uses a lot of undocumented/internal API from Unity which may not work at all in feature version of Unity.

Before:

![](https://github.com/user-attachments/assets/8b53d3ac-9b29-43e8-b2fe-cc3926da857c)

After:

![](https://github.com/user-attachments/assets/85c3b44d-0a78-437c-bfb2-5c8b0a0d23a4)

### Netcode for Game Objects ###

Unity's [Netcode for Game Objects](https://docs-multiplayer.unity3d.com/netcode/current/about/) uses a custom editor that
`SaintsEditor` can not be applied to.

To use ability from `SaintsEditor`, the most simple way is to inherent from `SaintsField.Playa.SaintsNetworkBehaviour`

```csharp
using SaintsField.Playa;
using Unity.Netcode;
using UnityEngine;

public class RpcTestSaints : SaintsNetworkBehaviour  // inherent this one
{
    [PlayaInfoBox("Saints Info Box for Array")]  // SaintsEditor specific decorator
    public int[] normalIntArrays;

    [LayoutStart("SaintsLayout", ELayout.FoldoutBox)]  // SaintsEditor specific decorator
    public string normalString;

    [ResizableTextArea]
    public string content;

    public NetworkVariable<int> testVar = new NetworkVariable<int>(0);
    public NetworkList<bool> TestList = new NetworkList<bool>();

    [Button]  // SaintsEditor specific decorator
    private void TestRpc()
    {
        Debug.Log("Button Invoked");
    }
}
```

Result using `SaintsNetworkBehaviour`:

![image](https://github.com/user-attachments/assets/1ee1cf4e-8f3f-49d8-94c3-c37449246cdc)

Result using default one:

![image](https://github.com/user-attachments/assets/74952ea4-60f1-4327-8f17-4db6c06b820d)

The drawer is called `SaintsField.Editor.Playa.NetCode.SaintsNetworkBehaviourEditor`, in case if you want to apply it manually.

Please note: `NetworkVariable` and `NetworkList` will always be rendered at the top, just like Unity's default behavior. Putting it under `Layout` will not change this order and will have no effect.

If you do not want to inherent from `SaintsNetworkBehaviour` at all, please do `Tools` - `Saints Field` - `Enable SaintsEditor To NetworkBehavior`

### Scriptable Renderer Data ###

`ScriptableRendererData` uses `ScriptableRendererDataEditor` with IMGUI. Which makes `SaintsEditor` unable to kick-in.

To use the functions in SaintsEditor, inherent from `SaintsScriptableRendererData`

```csharp
using SaintsField.ScriptableRenderer;

public class MyScriptableRendererData: SaintsScriptableRendererData
{
    // ...
}
```

Result:

![](https://github.com/user-attachments/assets/0c5de2fb-53ae-471b-8b03-3c18040b1854)

To use URP, inherent from `SaintsUniversalRendererData`:

```csharp
using SaintsField.ScriptableRenderer;

public class MyUniversalRendererData : SaintsUniversalRendererData
{
    // ...
}
```

![](https://github.com/user-attachments/assets/e25bc1a9-8b9e-48c6-84a1-9be7e8f6781e)

Note: this requires you to enable `SaintsEditor` in project too. If you can not, you also need to inherent from `SaintsScriptableRendererFeature`

```csharp
using SaintsField.ScriptableRenderer;

public class MyRendererFeature: SaintsScriptableRendererFeature
{
    // ...
}
```

If you do not want to inherent from `SaintsUniversalRendererData` at all, please do `Tools` - `Saints Field` - `Enable SaintsEditor To Scriptable Rendererer`

### `Unity.Mathematics` ###

`Unity.Mathematics` is supported by `ShowInInspector` and `Button`

Unity forget to make a drawer for `Unity.Mathematics.half`. It's now handled by SaintsField. In case Unity added it back someday, you can disable this function by add marco `SAINTSFIELD_UNITY_MATHEMATICS_FIX_DRAWER_DISABLE`. (Please read the "Add a Marco" section)

### SaintsBuild Support ###

If you have [`SaintsBuild`](https://github.com/TylerTemp/SaintsBuild) support, the auto-restored asset will have a notice with all field disabled. It also allows you to one-click remove the auto-restore function and modify the asset within play mode.

![SaintsBuild Toggle](https://github.com/user-attachments/assets/3a718584-ac0c-4f4e-a5f4-61afa100daac)

## Extended Serialization ##

### Overview ###

`SaintsEditor` supports some types that usually can not be serialized. To use this function:

1.  Ensure the type is supported by this functionality
2.  Add `[SaintsSerialized]` for these fields or properties. Does not matter if the field is public/private etc.
3.  ensure the containing class/struct (and its containing parent classes/structs) of these fields/properties is marked with keyword `partial`

If a field is not supported, the default serialization provided by Unity will be used.

The optional `Assets/Editor Default Resources/SaintsField/Config.SaintsConstSourceGenerator.additionalfile` accepts `debug = 0` or `debug = 1`. Debug defaults to `0` when the file does not exist.

### `Dictionary<,>` ###

You can mark a `dictionary` directly for serialization. SaintsField will internally use `SaintsDictionary` to serialize it.

```csharp
// Note the `partial`!
public partial class SerDictionaryExample : MonoBehaviour
{
    [Serializable]
    public struct Sub
    {
        public string subString;
        public int subInt;
    }

    // normal serializable
    [SaintsSerialized] public Dictionary<int, Sub> dictIntToStruct;
    // interface is also supported, just like SaintsDictionary
    [SaintsSerialized] private Dictionary<int, IInterface1> _dictInterface;

    // can be nested inside array/list, just like a normal serializable type
    [SaintsSerialized] private Dictionary<IInterface1, int>[] _dictInterfaceArr;
    [SaintsSerialized] private List<Dictionary<IInterface1, IInterface1>> _dictInterfaceLis;
}
```

![](https://github.com/user-attachments/assets/37166a71-cd58-4765-aec4-5c9aabdb02b1)

Because it uses `SaintsDictionary` internally, if you want to receive the field value for `OnValueChanged`, you need to use `IDictionary<,>` or `SaintsDictionary<,>` as callback parameter.

```csharp
[SaintsSerialized, OnValueChanged(nameof(ChangedWatcher))] private Dictionary<string, int> _myDictionary;

// Either `IDictionary` or `SaintsDictionary` type 
private void ChangedWatcher(IDictionary<string, int> dic) => Debug.Log(dic);
```

### `HashSet<>` ###

You can mark a `HashSet` directly for serialization. SaintsField will internally use `SaintsHashSet` to serialize it.

It support serializable types, abstract class/struct types, and interface types as element type.

```csharp
// Note the `partial`!
public partial class SerDictionaryExample : MonoBehaviour
{
    [SaintsSerialized]
    public HashSet<string> stringHashSet;
    [SaintsSerialized]
    public HashSet<IInterface1> refHashSet;
}
```

![](https://github.com/user-attachments/assets/31bcdf71-419a-4eb6-a57f-31030fe6d0b0)

### `interface`  ###

> [!WARNING]
> Not work with `OnValueChanged` yet

Serialize any interface type, either of a Unity Object, or a serializable class/struct.

This is the same as `SaintsInterface<>`, but now you can simply use the interface type directly.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set all parent class/struct to `partial`

```csharp
using SaintsField;

// Note the `partial`!
public partial class SerInterfaceExample : SaintsMonoBehaviour
{
    [SaintsSerialized] private IInterface1 _interface1;
}

// use in a normal class/struct, set parents partial recursively
public partial class SerInterfaceExample : SaintsMonoBehaviour
{
    // Use inside class/struct, you need to set as `partial`, together with all it's container
    [Serializable]
    public partial struct SerInterfaceStruct
    {
        [SaintsSerialized] private IInterface1 _interface1InStruct;
    }

    public SerInterfaceStruct structWithInterface;
}
```

![](https://github.com/user-attachments/assets/73f25e31-affb-43c5-a7c6-0bc0c47e3a8f)

### `long`/`ulong` Enum ###

You can serialize a `long`/`ulong` base typed `enum` with `SaintsSerialized`, which is not supported by Unity.

1.  **IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial`
2.  Add `[SaintsSerialized]` to your enum field


```csharp
// IMPORTANT: partial class

using SaintsField.Playa;

public partial class MyBehavior: MonoBehaviour
{
    [Flags]  // no need to use Serializable, because Unity just can not serialize it.
    public enum TestULongEnum: ulong
    {
        None = 0,
        First = 1,
        Second = 1 << 1,
        Third = 1 << 2,
        All = First | Second | Third,
    }

    public enum TestULongEnumNormal: ulong
    {
        None,
        First,
        Second,
        Third,
    }

    [FormerlySerializedAs("MyOldName")]  // FormerlySerializedAs works too
    [SaintsSerialized] public TestULongEnum ULongEnumPub;
    [SaintsSerialized] public TestULongEnumNormal ULongEnumNormalPub;
    // EnumToggleButtons is supported too
    [SaintsSerialized, EnumToggleButtons] public TestULongEnum ULongEnumPubBtns;

    [Serializable]  // use inside class/struct requires `partial` keyword too
    public partial class MyClass
    {
        [SaintsSerialized]  // This work inside a normal class/struct. Note the `partial`!
        public MyULongEmun myEnum;
    }

    // We don't need `SaintsSerialized` for this field
    public MyClass myClass;
}
```

![](https://github.com/user-attachments/assets/0073e76b-51e0-4efe-a9c3-7614d0d34834)

This can work with `EnumToggleButtons`.

### `DateTime`  ###

Serialize a `DateTime` type.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set class/struct to `partial`, and all the class/struct's parent class/struct.

```csharp
using SaintsField;

// set as partial
public partial class SerDateTimeExample : MonoBehaviour
{
    [SaintsSerialized]
    private DateTime _dt;
}


// partial here too
public partial class SerDateTimeExample : MonoBehaviour
{
    [Serializable]   // if you use inside a normal class/struct, set parents partial recursively
    public partial class MyClass
    {
        [SaintsSerialized]
        private DateTime[] _dtArray;
    }

    // No SaintsSerialized here, it's just a class/struct
    public MyClass myClass;
}
```

[![video](https://github.com/user-attachments/assets/4acd7add-0f25-4f79-aa12-4112157e503d)](https://github.com/user-attachments/assets/7f7ba667-681b-48ff-86ae-171623204636)

### `TimeSpan`  ###

Serialize a `TimeSpan` type.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set all parent class/struct to `partial`

```csharp
using SaintsField;

// note the partial
public partial class SerTimeSpanExample : MonoBehaviour
{
    [SaintsSerialized]
    private TimeSpan _dt;

    [SaintsSerialized]
    private List<TimeSpan> _dtList;
}

// use in a normal class/struct, set parents partial recursively
public partial class SerTimeSpanExample : MonoBehaviour
{
    [Serializable]
    public partial class MyClass
    {
        [SaintsSerialized]
        private TimeSpan[] _dtArray;
    }

    // No SaintsSerialized here
    public MyClass myClass;
}
```

![](https://github.com/user-attachments/assets/cd6b1135-6935-4366-940a-6f0c2a550c2f)

### `Guid` ###

Serialize a `Guid` type.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set all parent class/struct to `partial`

```csharp
using SaintsField;

// note the partial
public partial class SerGuidExample : MonoBehaviour
{
    [SaintsSerialized]
    private Guid _guid;

    [SaintsSerialized]
    private List<Guid> _guidList;
}

// use in a normal class/struct, set parents partial recursively
public partial class SerGuidExample : MonoBehaviour
{
    [Serializable]
    public partial class MyClass
    {
        [SaintsSerialized]
        private Guid[] _guidArray;
    }

    // No SaintsSerialized here
    public MyClass myClass;
}
```

![](https://github.com/user-attachments/assets/770ffe85-91cf-4d01-94a0-28a059610d49)

### `decimal` ###

Serialize a `decimal` type.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set all parent class/struct to `partial`

```csharp
using SaintsField;

// note the partial
public partial class SerDecimalExample : MonoBehaviour
{
    [SaintsSerialized]
    private decimal _dec;

    [SaintsSerialized]
    private List<decimal> _decList;
}

// use in a normal class/struct, set parents partial recursively
public partial class SerDecimalExample : MonoBehaviour
{
    [Serializable]
    public partial class MyClass
    {
        [SaintsSerialized]
        private decimal[] _decArray;
    }

    // No SaintsSerialized here
    public MyClass myClass;
}
```

![](https://github.com/user-attachments/assets/0f8d6994-5149-441e-b3b0-20a93aa9a421)

**Unit**

`Unit` also works with a `decimal` field drawn through `SaintsSerialized`:

```csharp
[SaintsSerialized, Unit(EUnit.Kilogram, EUnit.Pounds)]
private decimal weightInKilograms = 3.75m;
```


### Two-Dimensional Array ###

You can serialize a two-dimensional rectangular array directly. SaintsField will internally use `SaintsArray2DR` to serialize it.

**IMPORTANT**: Set your `MonoBehaviour`/`ScriptableObject` to `partial` if the field is declaration inside. If it's inside a normal class/struct, you need to set all parent class/struct to `partial`

```csharp
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

public partial class GridExample : MonoBehaviour
{
    [SaintsSerialized]
    private bool[,] grid = new bool[2, 3];

    [SaintsSerialized, SaintsArray2DR(transpose: true)]
    private bool[,] gridHeightFirst = new bool[2, 3];
}
```

![](https://github.com/user-attachments/assets/ebabf081-31f3-44b8-a98e-4122d4c68811)

## `SaintsEditorWindow` ##

### Overview ###

An `EditorWindow` class to easily create an editor (a bit like Odin's `OdinEditorWindow`), with support of `StartEditorCoroutine`
and `StopEditorCoroutine`

### Usage & Example ###


Basic usage: inherent from `SaintsField.Editor.SaintsEditorWindow`

```csharp
#if UNITY_EDITOR
using SaintsField.Editor;

public class ExamplePanel: SaintsEditorWindow
{

    [MenuItem("Window/Saints/Example/SaintsEditor")]
    public static void OpenWindow()
    {
        EditorWindow window = GetWindow<ExamplePanel>(false, "My Panel");
        window.Show();
    }

    // fields
    [ResizableTextArea]
    public string myString;

    [ProgressBar(100f)] public float myProgress;

    // life-cycle: OnUpdate function
    public override void OnEditorUpdate()
    {
        myProgress = (myProgress + 1f) % 100;
    }

    [ProgressBar(100f)] public float myCoroutine;

    // Layout supported
    [LayoutStart("Coroutine", ELayout.Horizontal)]

    private IEnumerator _startProcessing;

    // Button etc supported
    // EditorCoroutine supported
    [Button]
    public void StartIt()
    {
        StartEditorCoroutine(_startProcessing = StartProcessing());
    }

    [Button]
    public void StopIt()
    {
        if (_startProcessing != null)
        {
            StopEditorCoroutine(_startProcessing);
        }

        _startProcessing = null;
    }

    private IEnumerator StartProcessing()
    {
        myCoroutine = 0;
        while (myCoroutine < 100f)
        {
            myCoroutine += 1f;
            yield return null;
        }
    }

    // Other life-cycle
    public override void OnEditorEnable()
    {
        Debug.Log("Enable");
    }

    public override void OnEditorDisable()
    {
        Debug.Log("Disable");
    }

    public override void OnEditorDestroy()
    {
        Debug.Log("Destroy");
    }
}

#endif
```

[![video](https://github.com/user-attachments/assets/a724f450-0d36-4b39-aada-c180d2d8990b)](https://github.com/user-attachments/assets/f80f4de2-4d12-47dc-be82-aff2e3ba2c0b)

An example of using as a `ScriptableObject` editor (or any serializable object)

```csharp
#if UNITY_EDITOR
using SaintsField.Editor;
using SaintsField.Playa;

public class ExampleSo: SaintsEditorWindow
{
    [MenuItem("Window/Saints/Example/ScriptableEditor")]
    public static void OpenWindow()
    {
        EditorWindow window = GetWindow<ExampleSo>(false, "Scriptable Editor");
        window.Show();
    }

    [
        AdvancedDropdown(nameof(ShowDropdown)),
        OnValueChanged(nameof(TargetChanged))
    ]
    public ScriptableObject inspectTarget;

    [WindowInlineEditor]  // this will inline the serialized object editor
    public Object editorInlineInspect;

    private IReadOnlyList<ScriptableObject> GetAllSo() => Resources.LoadAll<ScriptableObject>("");

    private Dropdown<ScriptableObject> ShowDropdown()
    {
        Dropdown<ScriptableObject> down = new Dropdown<ScriptableObject>();
        down.Add("[Null]", null);
        foreach (ScriptableObject scriptableObject in GetAllSo())
        {
            down.Add(scriptableObject.name, scriptableObject);
        }

        return down;
    }

    private void TargetChanged(ScriptableObject so)
    {
        Debug.Log($"changed to {so}");
        editorInlineInspect = so;
        titleContent = new GUIContent(so == null? "Pick One": $"Edit {so.name}");
    }

    [LayoutStart("Buttons", ELayout.Horizontal)]

    [Button]
    private void Save() {}

    [Button]
    private void Discard() {}
}
#endif
```

[![video](https://github.com/user-attachments/assets/855b628a-0c3a-4cc1-90b7-115d401f1cfa)](https://github.com/user-attachments/assets/665ebe8a-22b1-4df8-8f20-47fa8b23e3b9)

### Life Cycle & Functions ###

The following are the life cycle functions, some are wrapped around Unity EditorWindow's default life cycle callback:

*   `public virtual void OnEditorDestroy()` -> [OnDestroy](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/EditorWindow.OnDestroy.html)
*   `public virtual void OnEditorEnable()` -> [OnEnable](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ScriptableObject.OnEnable.html)
*   `public virtual void OnEditorDisable()` -> [OnDisable](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ScriptableObject.OnDisable.html)
*   `public virtual void OnEditorUpdate()`: like `OnUpdate`, gets called every 1 millisecond in UI Toolkit, and every frame when user have interactive in IMGUI.
*   `public void StartEditorCoroutine(IEnumerator routine)`: like `StartCoroutine`, but for editor coroutine. No return value.
*   `public void StopEditorCoroutine(IEnumerator routine)`: like `StopCoroutine`, but for editor coroutine.

### `EditorToast` ###

`SaintsEditorWindow` provides convenience methods that show a toast in the current window.

Available methods:

*   `EditorToast(string message, Toast.Options? options = null)`
*   `EditorToastSuccess(string message, Toast.Options? options = null)`
*   `EditorToastInfo(string message, Toast.Options? options = null)`
*   `EditorToastWarning(string message, Toast.Options? options = null)`
*   `EditorToastError(string message, Toast.Options? options = null)`
*   `EditorToastLoading(string message, Toast.Options? options = null)`

Example:

```csharp
using SaintsField.Editor;
using SaintsField.Playa;

public class SaveWindow : SaintsEditorWindow
{
    [Button]
    private IEnumerator Btn()
    {
        for (int i = 0; i < 10; i++)
        {
            if (i % 3 == 0)
            {
                EditorToastWarning($"Failed to save {i}");
            }

            yield return new WaitForSeconds(0.2f);
        }

        EditorToastSuccess("Save Finished!");
    }
}
```

[![video](https://github.com/user-attachments/assets/7702b515-fe7c-4805-97a4-f024f08169f0)](https://github.com/user-attachments/assets/ba825335-f356-4d2b-b787-7bd4c21035aa)

See Misc - Toast for more information

### `WindowInlineEditor` ###

This decorator only works in `SaintsEditorWindow`. It'll render the target object's editor in the window. Not work for array/list.

See the example above.

## Misc ##

### Toast ###

`SaintsField.Editor.Toast` shows a toast. API and behavior similar to [mui-sonner](https://mui-sonner.tsotne.co.uk/) (except the promise API)

It displays the toast at the bottom right of current window.

![](https://github.com/user-attachments/assets/8a3c49fc-2f76-48bb-8b32-2f39076fb2b1)

**API**

All creation methods return the created `Toaster`, or `null` when no UI Toolkit root can be found:

*   `Toast.Show(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Success(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Info(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Warning(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Error(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Loading(string message, Toast.Options? options = null, VisualElement element = null)`
*   `Toast.Dismiss(Toaster toaster = null, VisualElement element = null)`

about `Toast.Dismiss()`:
*   toaster != null: dismiss one toast.
*   element != null: dismiss all toast in window where element lives
*   `Toast.Dismiss()`: find the active window and dismiss all toasts inside

**`Toast.Options`**

*   `string Description`: secondary text rendered below the message.
*   `double? Duration`: auto-close delay in milliseconds. `null` uses the container default of 4000 milliseconds. `double.PositiveInfinity` or `<=0` to never auto-close. `Toast.Loading` also has no default auto-close.
*   `string Icon`: a custom icon resource path. See `LabelText` to know how the resource is found
*   `Color? IconColor`: an optional tint applied to the custom icon. The default is white.
*   `bool CloseButton`: shows a close button when `true`.
*   `Toast.ActionOptions? Action`: adds an action button.
*   `Action<Toaster> OnDismiss`: called when the toast is dismissed explicitly.
*   `Action<Toaster> OnAutoClose`: called when the duration expires.

**`Toast.ActionOptions`**

*   `string Label`: action button text.
*   `Action OnClick`: callback invoked before the toast is dismissed.

Example:

```csharp
using SaintsField.Editor;
using SaintsField.Editor.UIToolkitElements.ToasterDrawer;
using UnityEngine;

Toast.Show("Default notification");
Toast.Success("Operation completed successfully");
Toast.Info("Here is some useful information");
Toast.Warning("This action may need attention");
Toast.Error("Something went wrong");

// Loading toasts remain until dismissed unless Duration is set.
Toaster loading = Toast.Loading("Loading data", new Toast.Options
{
    CloseButton = true,
});

// Later:
Toast.Dismiss(loading);
```

[![video](https://github.com/user-attachments/assets/53be4244-0bb0-4b5f-8358-7ad9e84dd136)](https://github.com/user-attachments/assets/e94cdc69-23f5-430b-8dcf-f9bc92192f43)

Config Example:

```csharp
using SaintsField.Editor;
Toast.Info("My toast", new Toast.Options
{
    Description = "My description",
    Duration = double.PositiveInfinity,
    Icon = "star.png",  // or: Assets/my/pic.png
    IconColor = EColor.Gold.GetColor(),
    CloseButton = true,
});
```

![](https://github.com/user-attachments/assets/357d0ef8-7798-4e3c-9dc9-3b754c65081e)

Action and callbacks

```csharp
using SaintsField.Editor;
using UnityEngine;

Toast.Show("Event created", new Toast.Options
{
    Action = new Toast.ActionOptions
    {
        Label = "Undo",
        OnClick = () => Debug.Log("Undo"),
    },
    OnDismiss = toaster => Debug.Log($"Dismissed {toaster.Text.text}"),
    OnAutoClose = toaster => Debug.Log($"Auto-closed {toaster.Text.text}"),
});
```

**Targeting a window**

Pass any `VisualElement` from a window to target that window explicitly. Usually, you won't need this API. 

```csharp
Toast.Success("Saved", element: saveButton);
```

The API finds the containing `EditorWindow` root. If `element` is omitted, the API uses:

```csharp
EditorWindow.focusedWindow ?? EditorWindow.mouseOverWindow
```

### About GroupBy ###

group with any decorator that has the same `groupBy` for this field. The same group will share even the width of the view width between them.

This only works for decorator draws above or below the field. The above drawer will not groupd with the below drawer, and vice versa.

`""` means no group.

### `EMode` ###

*   `EMode.Edit`: the Unity Editor is not playing
*   `EMode.Play`: the Unity Editor is playing
*   `EMode.InstanceInScene`: target is a prefab placed in a scene
*   `EMode.InstanceInPrefab`: target is inside a prefab (but is not the top root of that prefab)
*   `EMode.Regular`: target is at the top root of the prefab
*   `EMode.Variant`: target is at the top root of the prefab, and is also a variant prefab
*   `EMode.NonPrefabInstance`: target is not a prefab (but can be inside a prefab)
*   `EMode.PrefabInstance` = `InstanceInPrefab | InstanceInScene`
*   `EMode.PrefabAsset` = `Variant | Regular`

### Downpour System ###

> [!WARNING]
> In-Development feature. Unstable.
>
> Downpour system requires you to have a good understand of the internal implement of the code. It's not suggested to
> heavily use it

`ValueAttribute` (for SaintsField's nested type) & `KeyAttribute` (for dictionary key only) allows to down-pass an attribute into the nested target for 
combo data types provided by SaintsField, e.g `SaintsDictionary<>`, `SaintsArray`

Even though `SaintsArray` is used to mimic the behavior of a nested array, it still requires downpour to inject into target
fields.

For example

```csharp
[ValueAttribute(1, typeof(LabelTextAttribute), "Random Pool <index/>")]  // top level label change
[ValueAttribute(2, typeof(LabelTextAttribute), "Option <index/>")]  // inside level label change
[ValueAttribute(2, typeof(ExpandableAttribute))]  // item apply [Expandable]
public SaintsArray<Scriptable>[] exampleExpand;
```

![](https://github.com/user-attachments/assets/b6275f1d-2f11-4ab3-9227-551220e94fde)

Dictionary can also downpour

```csharp
[KeyAttribute(typeof(ExpandableAttribute))]  // [Expandable] to key
[ValueAttribute(2, typeof(ExpandableAttribute))]  // [Expandable] to value's item (depth=1 to array, 2 to array's item)
public SaintsDictionary<Component, Scriptable[]> exampleDict;
```

![](https://github.com/user-attachments/assets/1debd115-41f2-4738-a07e-9b5fa97942b9)

**Callbacks**

```csharp
// can not omit `false` because of the constructor of this attribute
// and yeah, blame microslop's design
[ValueAttribute(2, typeof(InfoBoxAttribute), "$../../" + nameof(GetMessage), false)]  
public SaintsArray<int>[] callbackNote;

private string GetMessage(int num) => num >= 0? "": $"Should not be negative: {num}";
```

![](https://github.com/user-attachments/assets/1f291b16-1af9-4a37-a7e9-ccb755f3f477)

### Saints XPath-like Syntax ###

#### Overview ####

This part is how a target is found, a simplified [XML Path Language](https://developer.mozilla.org/en-US/docs/Web/XPath).

basic syntax: `step/step/step...`

for each step: `axis::nodetest[predicate][predicate OR predicate]/othersteps...`

Please note: powerful as the seems, there are many edge cases I have not covered yet. Report an issue if you face any.

**`nodetest`**

`nodetest` is like a path, use `/` to separate, `//` means any descendant

`.` means current object, `..` means parent, `*` means any node.

`nodetest` always starts from the current object.

```csharp
// `DirectChild` object under this object
[GetByXPath("/DirectChild")] public GameObject directChild;
// Search all children that starts with `StartsWith`,
// under which, search all children ends with `Child`
// and get all the direct children of that.
[GetByXPath("//StartsWith*//*Child/*")] public Transform[] searchChildren;
```

**`axis`**

`axis` redirect the target point

*   `ancestor::`: all parents
*   `ancestor-or-self::`: the object itself, and all it's parents.
*   `ancestor-inside-prefab::`: all parents inside this prefab
*   `ancestor-or-self-inside-prefab::`: the object itself, and all it's parents inside this prefab
*   `parent::`: parent of the object
*   `parent-or-self::`: the object itself, and it's parent
*   `parent-inside-prefab::`: parent inside this prefab
*   `parent-or-self-inside-prefab::`: this object itself, and it's parent inside this prefab
*   `scene::`: root of the active scene
*   `prefab::`: root of the current prefab
*   `resources::`: `Resources`
*   `assets::`: root folder `Assets`
*   `gameObject::`: current GameObject. This will 
*   `field::`: the decorated field/property's current value (the current element for an array/list element).
*   `serialized-property::`: the original `SerializedProperty`.

```csharp
// search all parents that starts with `Sub`
[GetByXPath("ancestor:://Sub*")] public Transform ancestorStartsWithSub;

// search object itself, and all it's parents, which contains `This`
[GetByXPath("ancestor-or-self::*This*")] public Transform[] parentsSelfWithThis;

// search current scene that ends with `Camera`
[GetByXPath("scene:://*Camera")] public Camera[] sceneCameras;

// get the first folder starts with `Issue`, and get all the prefabs
[GetByXPath("assets:://Issue*/*.prefab")] public GameObject[] prefabs;
```

**`attribute`**

`attribute` allows you to extract an attribute from a target, starting with a `@` letter. Normally, `{}` means it
can be directly executed on the target.

*   `@layer`: Get the layer string name
*   `@{layer}`: Get the layer mask (int)
*   `@{tag}`: Get the tag value
*   `@{gameObject}`: Get the `gameObject` (this is the default behavior)
*   `@{transform}`: Get the `transform`
*   `@{rectTransform}`: Get the `RectTransform`. This is just a shortcut of`GetComponent(RectTransform)`
*   `@{activeSelf}`/`@{gameObject.activeSelf}`
*   `@as(T)`: keep the current target when assignable to the type, including base classes and interfaces; otherwise return no match. 

    e.g. `@{GetMyScriptableObjects()}[*]/@as(MyEnemyConfig)` returns matching scriptableObjects
*   `@not-as(T)`: reverse of `@as(T)`
*   Component(s)
    For component(s), there are 8 forms:
    *   `@get-components()`: get all components. The results get flatten for multiple tagets
    *   `@get-components(T)`: get all components of type `T`. The results get flatten for multiple tagets
    *   `@{GetComponents()}`: get all components. The result is a list for multiple tagets thus you may need `[INDEX]`
    *   `@{GetComponents(T)}`: get all components of type `T`. The result is a list for multiple tagets thus you may need `[INDEX]`
    *   `@get-component()`: get first component.
    *   `@get-component(T)`: get first component of type `T`.
    *   `@{GetComponent()}`: get first component.
    *   `@{GetComponent(T)}`: get first component of type `T`.

    Namespace is allowed for `T` like `GetComponent(MyNameSpace.MyScript)`.
    Base class/interface is allow allowed, but generic class is not supported.

*   `@{CallFunction()}`/`@{FieldOrProperty.CallFunction()}` etc.

    Please note: this is not an actual code executing, and with these limits:
    1.  Parameters are not supported
    2.  indexing for array/list is allowed
    3.  indexing for dictionary only supports `string` key type, and single quote / double quote are the same
    Thus You can continuously chain the calling like: `@{MyFunction()[-1].someField['key']}`

Because some targets (like `GetComponents`) returns a list/array. However, XPath itself allows multiple targeting filter out.
So, for `@{...}`, if the result is list/array, the collection will be kept. For example:

```
Root
|- GO1 (Component: A)
|- GO2 (Component: B)
```

To query `Root/*@{GetComponents()}` will results as `[ [transform, A], [transform, B] ]`

To query `Root/*@get-components()` will results as `[ transform, A, transform, B ]` because `@get-components()` is auto-flatten

And `[*]` can flatten the list/array, thus `@get-components()` is just an alias of `@{GetComponents()}[*]`

Depending on the target, how the plain `NAME` is down-walked is different. For example:

`MyField/NextOne`

If `MyField` is an GameObject, then we will search `NextOne` in it's directly children. Wildcard match like `MyField/*One` is supported

If `MyField` is an object (instance etc), then we will look at it's field/property/method named `NextOne`. Wildcard match like `MyField//NextOne` or `MyField/*One` is not supported.

Example: 

```csharp
// 1.  search all the children which has `FunctionProvider` script, grab the first result
// 2.  call `GetTransforms()` as the results
// 3.  use `[*]` to flatten the list
// 4.  from the results, get first direct children named "ok"
[GetByXPath("//*@{GetComponent(FunctionProvider)}/@{GetTransforms()}[*]/ok")] public GameObject[] getObjs;

// FunctionProvider.cs
public class FunctionProvider : MonoBehaviour
{
    // Example of returning some target
    public Transform[] GetTransforms() => transform.Cast<Transform>().ToArray();
}
```

**`filter`**

`filter` check if the results match the expected condition. There are two types of filter:

*   index filter:

    either just use the index: `child*[1]` (second one), `child*[last()]`/`child*[-1]` (last one)

    or compared value: `child*[index() > 3]`

*   value filter: use any `attribute` mentioned above, can work together with `>`, `!=` etc. for comparison. e.g. `[@{someField.activeSelf}][@layer = "UI"]`

using multiple filters means all conditions must be met. Otherwise, use the keyword `OR`: `[@get-component(Collider) OR @get-component(MyScript)]`

```csharp
// find the first main camera in the scene
[GetByXPath("scene:://[@{tag} = MainCamera]")] public Camera mainCamera;

// find the prefabs with component "Hero"
[GetByXPath("assets:://Heros/*.prefab[@GetComponent(Hero)]")] public Camera mainCamera;
```

#### Auto Getter ####

All auto getter (`GetByXPath` related attributes) uses XPath-like syntax; it by default started at current gameObject

which means 

`Child1/Content`

The `Child1` will be looked from the directly children of current GameObject, and then the `Content` in `Child1`

#### Callback ####

For all callback related parameter like `ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, `RequiredIf`, `FieldShowIf`, `FieldHideIf`, `FieldEnableIf`, `FieldDisableIf`,
and the `show` parameter in `InfoBox`, `AboveText` etc.

They use this XPath-like syntax, but the start point is from the current field. 

For example, by using upwalk, `damage` will only be enabled if it's a member (field/propery) of `BuildObject` type (or its subtype)

```csharp
[Serializable]
public class BuildingAttackBrain
{
    [EnableIf("..@as(BuildObject)")]
    [InfoBox("Only available in BuildObject type", show: "..@not-as(BuildObject)")]
    public int damage;
}
```

you can also downwalk

```csharp
[Serializable]
public struct DownWalkProp
{
    public string myContent;
}

// same as: [AboveText("<field.myContent/>")]
[AboveText("$field::" + nameof(DownWalkProp.myContent))]
public DownWalkProp v2;
```

For decorators that accept a callback, you can usually use `$` to indicate that you want a callback. The callback can be a method, a property, or a field.

Use `\\$` if you do not want it to be a callback. This is useful for decorators like `LabelText`, `InfoBox` that the displaying string itself starts with `$`.

Using `$:` if the callback is a static/const field. We support the following style:

```csharp
namespace SaintsField.Samples.Scripts
{
    public class StaticCallback : SaintsMonoBehaviour
    {
        private static readonly string StaticString = "This is a static string";
        private const string ConstString = "This is a constant string";

        // using full type name
        [AboveText("$:SaintsField.Samples.Scripts." + nameof(StaticCallback) + "." + nameof(StaticString))]
        // using only type name. This is slow and might find the incorrect target.
        // We'll first search the assembly of this object. If not found, then search all assemblies.
        [InfoBox("$:" + nameof(StaticCallback) + "." + nameof(ConstString))]
        public int field;

#if UNITY_EDITOR
        private static Texture2D ImageCallback(string name) =>
            AssetDatabase.LoadAssetAtPath<Texture2D>(
                $"Assets/SaintsField/Editor/Editor Default Resources/SaintsField/{name}.png");
#endif

#if UNITY_EDITOR
        // use only field/method name. This will only try to search on the current target.
        [BelowImage("$:" + nameof(ImageCallback), maxWidth: 20)]
#endif
        public string imgName;

        [ShowInInspector] private static bool _disableMe = true;

#if UNITY_EDITOR
        [DisableIf("$:" + nameof(_disableMe))]
        [RequiredIf("$:" + nameof(_disableMe), false)]
#endif
        public string disableIf;
    }
}
```

You can skip the `namespace` part. And if you also skip the `type` part, we'll try to find the callback from the current type first, then search all types in the current assembly, and finally search all types in all assemblies.

### Syntax for Show/Hide/Enable/Disable/Required-If ###

This applies to `ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, `RequiredIf`, `PlayaShowIf`, `PlayaHideIf`, `PlayaEnableIf`, `PlayaDisableIf`.

These decorators accept many objects.

**By Default**

Passing many strings, each string is represent as a XPath-like target starting from current target. SaintsField will check the value accordingly. If it's a method at last, it'll also receive the field's value and index if it's inside an array/list.

If it resolved nothing matched, it's considered as false.

**Sub Field**

You can use dot (`.`) to obtain a sub-field from a field/property/method. This is useful if your condition is relayed on a sub-field of a field.

For more complex useage, see "Saints XPath-like Syntax" section

```csharp
using SaintsField;
[GetComponentInChildren, Expandable] public ToggleSub toggle;

// Show if toggle.requireADescription is a truly value
[ShowIf(nameof(toggle) + ".requireADescription")]
public string description;

// ToggleSub.cs
public class ToggleSub : MonoBehaviour
{
    [LeftToggle] public bool requireADescription;
}
```

[![video](https://github.com/user-attachments/assets/f001fd35-3dc3-469f-b08f-127ab0448984)](https://github.com/user-attachments/assets/082ab6db-f60a-43fa-8d84-42142b1f9398)

**Value Equality**

You can also pass a string, then followed by a value you want to compare with. For example:

```csharp
using SaintsField;

public int myInt;

[EnableIf(nameof(myInt), 2)] public int enableIfEquals2;
```

This field will only be enabled if the `myInt` is equal to `2`.

This can be mixed with many pairs:

```csharp
using SaintsField;

public int myInt1;
public int myInt2;

[EnableIf(nameof(myInt1), 2, nameof(myInt2), 3] public int enableIfMultipleCondition;
```

multiple conditions are logically chained accordingly. See each section of these decorators for more information.

**Value Comparison**

The string can have `!` prefix to negate the comparison.

And `==`, `!=`, `>` etc. suffix for more comparison you want. The suffix supports:

Comparison Suffixes:

*  `==`: equal to the next parameter
*  `==$`: equal, but the value is a callback by the next parameter
*  `!=`: not equal to the next parameter
*  `>`: greater than the next parameter
*  `>$`: greater than, but the value is a callback by the next parameter
*  `<`: less than the next parameter
*  `<$`: less than, but the value is a callback by the next parameter
*  `>=`: greater or equal to the next parameter
*  `>=$`: greater or equal, but the value is a callback by the next parameter
*  `<=`: less or equal to the next parameter
*  `<=$`: less or equal, but the value is a callback by the next parameter

Bitwise Suffixes:

*  `&`: bitwise and with the next parameter
*  `&$`: bitwise and, but the value is a callback by the next parameter
*  `^`: bitwise xor with the next parameter
*  `^$`: bitwise xor, but the value is a callback by the next parameter
*  `&==`: bitwise has flag of the next parameter
*  `&==$`: bitwise has flag, but the value is a callback by the next parameter

Some examples:

```csharp
using SaintsField;

public bool boolValue;
[EnableIf("!" + nameof(boolValue)), LabelText("Reverse!")] public string boolValueEnableN;

[Range(0, 2)] public int int01;

[EnableIf(nameof(int01), 1), LabelText("default")] public string int01Enable1;
[EnableIf(nameof(int01) + ">=", 1), LabelText(">=1")] public string int01EnableGe1;
[EnableIf("!" + nameof(int01) + "<=", 1), LabelText("! <=1")] public string int01EnableNLe1;

[Range(0, 2)] public int int02;
// we need the "==$" to tell the next string is a value callback, not a condition checker
[EnableIf(nameof(int01) + "==$", nameof(int02)), LabelText("==$")] public string int01Enable1Callback;
[EnableIf(nameof(int01) + "<$", nameof(int02)), LabelText("<$")] public string int01EnableLt1Callback;
[EnableIf("!" + nameof(int01) + ">$", nameof(int02)), LabelText("! >$")] public string int01EnableNGt1Callback;

// example of bitwise
[Serializable]
public enum EnumOnOff
{
    A = 1,
    B = 1 << 1,
}

[Space]
[Range(0, 3)] public int enumOnOffBits;

[EnableIf(nameof(enumOnOffBits) + "&", EnumOnOff.A), LabelText("&01")] public string bitA;
[EnableIf(nameof(enumOnOffBits) + "^", EnumOnOff.B), LabelText("^10")] public string bitB;
[EnableIf(nameof(enumOnOffBits) + "&==", EnumOnOff.B), LabelText("hasFlag(B)")] public string hasFlagB;
```

**Default Value Comparison**

When passing the parameters, any parameter that is not a string, means it's a value comparison to the previous one.

(Which also means, to compare with a literal string value, you need to suffix the previous string with `==`)

`[ShowIf(nameof(MyFunc), 3)]` means it will check if the result of `MyFunc` equals to `3`.

However, if the later parameter is a bitMask (an enum with `[Flags]`), it'll check if the target has the required bit on:

```csharp
using SaintsField;

[Flags, Serializable]
public enum EnumF
{
    A = 1,
    B = 1 << 1,
}

[EnumFlags]
public EnumF enumF;

[EnableIf(nameof(enumF), EnumF.A), LabelText("hasFlag(A)")] public string enumFEnableA;
[EnableIf(nameof(enumF), EnumF.B), LabelText("hasFlag(B)")] public string enumFEnableB;
[EnableIf(nameof(enumF), EnumF.A | EnumF.B), LabelText("hasFlag(A | B)")] public string enumFEnableAB;
```

### Add a Macro ###

Pick a way that is most convenient for you:

**Using Saints Menu**

Go to `Tools` - `Saints Field` to enable/disable functions you want

![Saints Menu](https://github.com/TylerTemp/SaintsField/assets/6391063/272e72c3-656c-47e4-adc6-75ba62f7f432)

**Using csc.rsp**

1.  Create file `Assets/csc.rsp`
2.  Write marcos like this:

    ```bash
    #"Enable DOTween"
    -define:SAINTSFIELD_DOTWEEN_ENABLE

    #"Disable Addressable"
    -define:SAINTSFIELD_ADDRESSABLE_DISABLE

    #"Disable AI Navigation"
    -define:SAINTSFIELD_AI_NAVIGATION_DISABLED

    #"Enable SaintsEditor project wide"
    -define:SAINTSFIELD_SAINTS_EDITOR_APPLY

    #"Enable the code analysis"
    -define:SAINTSFIELD_CODE_ANALYSIS
    ```

Note: `csc.rsp` can override settings by Saints Menu.

**Using project settings**

`Edit` - `Project Settings` - `Player`, find your platform, then go `Other Settings` - `Script Compliation` - `Scripting Define Symbols` to add your marcos. Don't forget to click `Apply` before closing the window.

### Auto Validator ###

A simple validation tool under `Tools` - `Saints Field` - `Auto Validator`

This tool allows you to check if some target has `Required` but not filled, or an auto getter (e.g. `GetComponentInChildren`) but not filled or mismatched. Auto getters error will give you a button to fix it there. Note the fix function might be broken if the target is inside a prefab.

You can specify the targets as you want. Currently, it supports scenes, and folder searching.

It can also specify if you want to skip the hidden fields (hidden by `ShowIf`, `HideIf`. Not work for `LayoutShowIf`, `LayoutHideIf`)

This tool is very simple, and will get more update in the future.

See [Auto Validator example code](https://github.com/TylerTemp/SaintsField/blob/master/Editor/AutoRunner/AutoRunnerTemplate.cs) to learn how to make a quick auto validator for a specific group of assets.

[![video](https://github.com/user-attachments/assets/bf5e7b7a-c15c-4fa4-92b9-53621d41ccb4)](https://github.com/user-attachments/assets/76683bc3-cfea-4952-9377-788e02d7e075)

**Unity Cli**

You (Or your AI?) can use Unity Cli to validate a target, either be scenes, assets, addressable, or specific target/folder

*   `unity command saintsfield validate_opened_scenes`: validate all GameObject in opened scenes
*   `unity command saintsfield validate_build_scenes`: validate all GameObject in build scene list
*   `unity command saintsfield validate_addressable_assets`: validate all assets in addressable (except addressable scenes)
*   `unity command saintsfield validate_addressable_scenes`: validate all GameObject in scenes in addressable
*   `unity command saintsfield validate_by_global_id <global_id>`: validate a target of a global id (can be scene object, asset etc.)
*   `unity command saintsfield validate_by_config <path_to_auto_validator.asset>`: validate by config created/saved by Auto Validator window

### Use With Other Drawers ###

`SaintsField` is designed to be compatible with other drawers if

1.  The attribute in SaintsField does not says "Enable `SaintsEditor` before using"
2.  the drawer itself respects `unity-label` class to Label for UI Toolkit
3.  if the drawer hijacks the `CustomEditor`, it must fall to the rest drawers

Note about [OdinInspector](https://odininspector.com/): Odin is IMGUI based with UI Toolkit partly supported. It has label align issue with UI Toolkit. I asked them in discord but never get response. Using `SaintsField` with `Odin`, you might see incorrect label width.


## Material Editor ##

### Overview ###

> [!WARNING]
> Experimental Features. May have issues, please report. May get breaking changes without major version number pumping.

Material Editor brings Layout System, `InfoBox`, `LabelText` etc into Material (Shader) Inspector

Requries Unity 6000.1+

Enable this feature: `Tools` - `Saints Field` - `Enable Saints Material Editor`

### Rich Text ###

Attributes like `LabelText`, `InfoBox`, etc. use a small DSL for rich text because
ShaderLab/HLSL has some limitation on parameters. Some limitation is from Unity design where Rider IDE takes in (not an actual ShaderLab limit),
but is still been counted in (e.g. `.5.6` is a fine syntax in ShaderLab, but Rider will reject it) so IDE won't complain.

*   Tag: `_tag.value.` to open a tag with value. `_.` to close the most recently opened tag.
*   no value tag: `_b..` becomes `<b>`.

Support all builtin rich text tag of unity

Examples:

*   `_b..My Bold Text_.`: `<b>My Bold Text</b>`
*   `_i..My Italic Text_.`: `<i>My Italic Text</i>`
*   `_size.16.My Large Text_.`: `<size=16>My Large Text</size>`
*   `_color.red.My Red Text_.`: `<color=red>My Red Text</color>`
*   `_color.FF8800.My Orange Text_.`: `<color=#FF8800>My Orange Text</color>`

Color supports:
1. builtin color names
2. SaintsField color names
3. `FFF`, `FFFFFF`, `FFFFFFFF` styles

Because `,` is been treated as parameter separator, so use `_` to escape it for text:

*   `[AboveText(Hi_, there)]`: [AboveText("Hi, there")] 

example: 

```hlsl
[InfoBox(_color.red.Check the tint_., warning)]
[LabelText(_color.FF8800._b..Tint_._. _size.10.r_, g_, b_, a_.)]
[AboveText(_i..Choose a color)]
[BelowText(Hi_, there)]
_Tint ("Tint", Color) = (1, 1, 1, 1)
```

Result:

![](https://github.com/user-attachments/assets/00ebadbc-3fe7-4e6d-b435-4ed01c997d94)

### `Tooltip` ###

Show a tooltip when hovering over the field. Supports the rich text DSL above.

```hlsl
[Tooltip(_color.yellow.Warning_. This changes the brightness)]
_Intensity ("Intensity", Float) = 1
```

Result:

![](https://github.com/user-attachments/assets/b30a8550-0a0a-45b8-99c6-678c5017a93f)

### `LabelText` ###

Change the label text of a property. Supports rich text. The shader property name itself stays the same.

```hlsl
[LabelText(_color.FF8800._b..Tint_._.)]
_Color ("Color", Color) = (1, 1, 1, 1)
```

Result:

![](https://github.com/user-attachments/assets/d25646d8-bfee-4763-9f73-2643da9d943f)

### `AboveText`/`BelowText` ###

Draw text above/below the property. Supports rich text.

```hlsl
[AboveText(_b..Choose a color_.)]
[BelowText(Hi_, there)]
_Tint ("Tint", Color) = (1, 1, 1, 1)
```

Result:

![](https://github.com/user-attachments/assets/80efd998-ac90-42ea-a13a-78a938cf31df)

### `InfoBox`/`BelowInfoBox` ###

Draw an info box above/below the property. Supports rich text.

Parameters:

*   The text to display.
*   Message type: `info` (default), `warning`, `error`, `none`.

```hlsl
[InfoBox(_color.red.Check the tint_., warning)]
[BelowInfoBox(This color is multiplied with the texture, info)]
_Tint ("Tint", Color) = (1, 1, 1, 1)
```

Result:

![](https://github.com/user-attachments/assets/f028ebe0-e6c8-407d-a0b1-1eddb4e185c4)

### `Min`/`Max` ###

Limit the minimum/maximum value of a property. Supports `Float`, `Range`, `Integer`, `Vector` and `Color`.

The parameter: 
*   number. use `_` (instead of `-`) for negative numbers, e.g. `_2.5` => `-2.5`.
*   numeric property name. 

```hlsl
[Min(0)]
[Max(10)]
_Intensity ("Intensity", Float) = 1

_UpperBound ("Upper Bound", Float) = 5

[Min(_2.5)]
[Max(_UpperBound)]
_Value ("Value", Float) = 0
```

For `Vector`/`Color`, `Min`/`Max` applyes to first number (`x`/`r`). Use `Min1`/`Max1`, `Min2`/`Max2`, `Min3`/`Max3` for the other numbers:

```hlsl
[Min(0)] [Max(1)]
[Min1(0)] [Max1(2)]
[Min2(0)] [Max2(3)]
[Min3(0)] [Max3(4)]
_Limits ("Limits", Vector) = (0, 0, 0, 0)
```

Result:

[![video](https://github.com/user-attachments/assets/54f290c6-f286-44ad-ae26-9927251c3f2d)](https://github.com/user-attachments/assets/6715cfe6-0f12-4b48-9680-37ec58b0df00)

### `MinMaxSlider` ###

Draw a min-max slider for a `Vector` property. `x` => min, `y` => max.

Requires two parameters: the lower and upper bounds of the slider. Like `Min`/`Max`, each can be a number or a numeric property name. Use `_` for negative numbers.

```hlsl
[MinMaxSlider(_5, 5)]
_Distance ("Distance", Vector) = (-2, 2, 0, 0)

_LowerBound ("Lower Bound", Float) = 0
_UpperBound ("Upper Bound", Float) = 10

[MinMaxSlider(_LowerBound, _UpperBound)]
_DynamicDistance ("Dynamic Distance", Vector) = (2, 8, 0, 0)
```

Result:

![](https://github.com/user-attachments/assets/87c6f35a-d9e8-4843-8905-6ccb8c2ca2d0)

### `Vector2`/`Vector3` ###

Show only two/three components of a `Vector` property. The shader still stores a four-component vector.

```hlsl
[Vector2] _Offset ("Offset", Vector) = (0, 0, 0, 0)
[Vector3] _Direction ("Direction", Vector) = (0, 1, 0, 0)
```

Result:

![](https://github.com/user-attachments/assets/3454cd0c-c50c-414e-93ce-2dac3bf9326a)

### `SingleLine` ###

Draw a texture property in one line, with a small preview and an object picker. Tiling and offset fields are not shown.

```hlsl
[SingleLine]
_BaseMap ("Base Map", 2D) = "white" {}
```

Result:

![](https://github.com/user-attachments/assets/a85a57cd-1acd-449e-895a-d57433015913)

### `KeywordOn`/`KeywordOff` ###

Enable/disable a shader keyword based on whether a texture is assigned. Only supports texture properties.

*   `KeywordOn`: enable the keyword when a texture is assigned, disable it when empty.
*   `KeywordOff`: disable the keyword when a texture is assigned, enable it when empty.

This updates the material keyword while the inspector is open. You still need to declare and use the keyword in your shader code.

```hlsl
[KeywordOn(_DETAIL_ON)]
_DetailMap ("Detail Map", 2D) = "" {}

[KeywordOff(_MASK_OFF)]
_MaskMap ("Mask Map", 2D) = "" {}
```

### `ShowIf`/`HideIf`/`EnableIf`/`DisableIf` ###

Show/hide or enable/disable a property based on a texture or shader keyword.

Each parameter needs a source prefix:

*   `texture._PropertyName`: true when the texture property has a texture assigned.
*   `keyword._KEYWORD_NAME`: true when the material has this keyword enabled.

For multiple parameters, `ShowIf` and `DisableIf` use AND, `HideIf` and `EnableIf` use OR. Multiple `ShowIf` attributes on the same property use OR between the attributes.

```hlsl
_DetailMap ("Detail Map", 2D) = "" {}
[Toggle(_MY_CUSTOM_KEYWORD)] _UseDetail ("Use Detail", Float) = 0

[ShowIf(texture._DetailMap, keyword._MY_CUSTOM_KEYWORD)]
_DetailStrength ("Detail Strength", Range(0, 1)) = 1

[HideIf(texture._DetailMap)]
_FallbackColor ("Fallback Color", Color) = (1, 1, 1, 1)

[EnableIf(keyword._MY_CUSTOM_KEYWORD)]
_DetailScale ("Detail Scale", Float) = 1

[DisableIf(texture._DetailMap, keyword._MY_CUSTOM_KEYWORD)]
_FallbackStrength ("Fallback Strength", Float) = 1
```

Result:

![](https://github.com/user-attachments/assets/7aaa3a61-1f72-4e5f-8f38-9e67bbd7c9f9)

### Layout System ###

Group properties with `LayoutStart`, `LayoutPop` and `LayoutEnd`.

*   `LayoutStart(name, [Optional] layoutType, [Optional] marginLeft)`: start a group.
*   `LayoutPop`: leave the current group, go back to its parent.
*   `LayoutEnd`: leave all groups, go back to root.

Supported layout types:

*   `Vertical` (default), `Horizontal`
*   `Background`, `Title`, `TitleOut`, `LabelField`
*   `Foldout`, `Collapse`, `Tab`
*   `TitleBox`, `FoldoutBox`, `CollapseBox`

Use `.` to combine layout types, e.g. `Horizontal.TitleBox`. `FoldoutBox` starts expanded, `CollapseBox` starts collapsed.

`marginLeft` adds space on the left. Use a leading `_` for a negative margin, e.g. `_10` means `-10`. Useful for indent/dedent

**Nested Groups**

Start another group inside the current one to nest it. The same name under the same parent reopens the same group.

```hlsl
[LayoutStart(Surface, TitleBox)]
_Tint ("Tint", Color) = (1, 1, 1, 1)

[LayoutStart(Details, FoldoutBox)]
_DetailMap ("Detail Map", 2D) = "" {}

[LayoutPop]
_Intensity ("Intensity", Float) = 1

[LayoutStart(Details)]
_DetailStrength ("Detail Strength", Float) = 1

[LayoutEnd]
_Outside ("Outside", Float) = 0
```

Result:

![](https://github.com/user-attachments/assets/6680e75e-ee15-43e5-bed4-9cde4f8d0e04)

**Horizontal**

```hlsl
[LayoutStart(Settings, Horizontal.TitleBox)]
_Metallic ("Metallic", Range(0, 1)) = 0
_Smoothness ("Smoothness", Range(0, 1)) = 0.5

[LayoutEnd]
_Outside ("Outside", Float) = 0
```

Result:

![](https://github.com/user-attachments/assets/62b06ab5-f7a4-4294-aab0-17b04ba39186)

**Tabs**

Each child group of a `Tab` group becomes a tab page. Use `LayoutPop` to leave the current page before starting the next one.

```hlsl
[LayoutStart(Settings, Tab)]
[LayoutStart(_icon.AudioSpatializerMicrosoft Icon.Surface)]
_Tint ("Tint", Color) = (1, 1, 1, 1)

[LayoutPop]
[LayoutStart(_icon.d_AudioEchoFilter Icon.Details)]
_DetailMap ("Detail Map", 2D) = "" {}

[LayoutPop]
[LayoutStart(_icon.d_AudioRandomContainer Icon.More)]
_Metallic ("Metallic", Range(0, 1)) = 0
_Smoothness ("Smoothness", Range(0, 1)) = 0.5

[LayoutEnd]
_Outside ("Outside", Float) = 0
```

Result:

![](https://github.com/user-attachments/assets/47c62738-63e4-4eac-93e5-d413c7f2b465)

### `LayoutShowIf`/`LayoutHideIf`/`LayoutEnableIf`/`LayoutDisableIf` ###

Show/hide or enable/disable an entire layout group. Uses the same condition parameters as `ShowIf` etc.

Put the condition before the `LayoutStart` it should apply to. Disabling a group disables its contents, while the title/foldout stays usable.

```hlsl
_DetailMap ("Detail Map", 2D) = "" {}
[Toggle(_DETAIL_ON)] _UseDetail ("Use Detail", Float) = 0

[LayoutShowIf(texture._DetailMap)]
[LayoutEnableIf(keyword._DETAIL_ON)]
[LayoutStart(Details, FoldoutBox)]
_DetailStrength ("Detail Strength", Range(0, 1)) = 1
_DetailScale ("Detail Scale", Float) = 1

[LayoutEnd]
_Outside ("Outside", Float) = 0
```

Result:

![](https://github.com/user-attachments/assets/4a1afebb-6e8a-47ff-8638-9bc0c26f7a95)

### `FormerlySerializedAs` ###

Help restore saved material values after renaming a shader property. Pass the old property name, including its `_` prefix if it has one.

> [!IMPORTANT]
> This requires you to manually click the button due to limitation of Unity. It write the value in the new property. This behavior is different than Unity's default `[FormerlySerializedAs]`

When the old saved value differs from the current value:

*   `Fix <property label>`: Apply to this property
*   `Fix <material name>`: Apply to current inspecting material(s)
*   `Fix All Materials`: find material assets using this shader and apply

```hlsl
// Previously: _OldIntensity ("Intensity", Float) = 1
[FormerlySerializedAs(_OldIntensity)]
_Intensity ("Intensity", Float) = 1

// Previously: _OldMap ("Base Map", 2D) = "white" {}
[FormerlySerializedAs(_OldMap)]
_BaseMap ("Base Map", 2D) = "white" {}
```

Result:

![](https://github.com/user-attachments/assets/6d15c70f-d097-4663-8dd8-ad8cb1835e35)
