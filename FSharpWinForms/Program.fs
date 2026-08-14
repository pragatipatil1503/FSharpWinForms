open System
open System.Drawing
open System.Windows.Forms

[<EntryPoint>]
let main argv =

    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    // Form
    let form = new Form()
    form.Text <- "My F# WinForms App"
    form.Size <- Size(500, 300)
    form.StartPosition <- FormStartPosition.CenterScreen

    // Label
    let label = new Label()
    label.Text <- "Enter your name:"
    label.Location <- Point(40, 40)
    label.AutoSize <- true

    // TextBox
    let textBox = new TextBox()
    textBox.Location <- Point(40, 70)
    textBox.Width <- 250

    // Button
    let button = new Button()
    button.Text <- "Click Me"
    button.Location <- Point(40, 110)
    button.Width <- 100

    // Result Label
    let resultLabel = new Label()
    resultLabel.Text <- ""
    resultLabel.Location <- Point(40, 160)
    resultLabel.AutoSize <- true

    // Button Click
    button.Click.Add(fun _ ->
        let name = textBox.Text.Trim()

        if String.IsNullOrWhiteSpace(name) then
            resultLabel.Text <- "Please enter your name."
        else
            resultLabel.Text <- $"Hello, {name}!"
    )

    // Add controls
    form.Controls.Add(label)
    form.Controls.Add(textBox)
    form.Controls.Add(button)
    form.Controls.Add(resultLabel)

    // Run application

    Application.Run(form)

    0