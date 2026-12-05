[<CompilationRepresentation(CompilationRepresentationFlags.ModuleSuffix)>]
module Moon.RichTextLabel

open Godot

let private names =
     [|"normal_font_size"; "bold_font_size"; "bold_italics_font_size"; "italics_font_size"; "mono_font_size" |]

let setFontSizeOverride size (label : RichTextLabel) =
    names
    |> Array.iter (fun n ->
        label.AddThemeFontSizeOverride(n, size)
    )
