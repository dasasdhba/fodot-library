[<AutoOpen>]
module Moon.RichTextLabelGame

open Moon
open Godot

[<CompilationRepresentation(CompilationRepresentationFlags.ModuleSuffix)>]
module RichTextLabel =

    /// make sure the label is visible in tree
    let testSize (content : string) (maxWidth : float32) (eps : float32) (label : RichTextLabel) =
        label.AutowrapMode <- TextServer.AutowrapMode.Off
        label.Text <- ""
        label.Size <- Vector2.Zero
        label.Text <- content

        let a = AsyncNode.NewIdle label

        task {
            do! a.Until (Unit (fun _ ->
                if label.Size.X > eps then
                    true
                else
                    label.Size <- Vector2.Zero
                    false
            ))

            let result = label.Size
            if result.X < maxWidth || maxWidth <= 0f then
                return result
            else

            let w = Vector2(maxWidth, 1f)
            label.AutowrapMode <- TextServer.AutowrapMode.WordSmart
            label.Text <- ""
            label.Size <- w
            label.Text <- content

            do! a.Until (Unit (fun _ ->
                if label.Size.Y > eps then
                    true
                else
                    label.Size <- w
                    false
            ))

            return label.Size
        }
