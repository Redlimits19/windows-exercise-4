using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic; // Needed for the List used in 'Clear' button

namespace MyFirstApp
{
    public partial class Form1 : Form
    {
        // --- Declare all the controls for the application ---
        private Label inputLabel;
        private TextBox inputTextBox;
        private CheckedListBox mainListView; // A CheckedListBox is perfect for the "selectors"

        private Button addButton;
        private Button clearButton;
        private Button deleteAllButton;
        private Button exitButton;

        public Form1()
        {
            InitializeComponent();

            // --- Window Properties ---
            this.Text = "My List Application";
            this.Size = new Size(400, 500); // Changed size to better fit the layout
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- Label for the Text Box ---
            inputLabel = new Label();
            inputLabel.Text = "I can input text here:";
            inputLabel.Location = new Point(20, 15);
            inputLabel.AutoSize = true;

            // --- Text Box for Input ---
            inputTextBox = new TextBox();
            inputTextBox.Location = new Point(20, 40);
            inputTextBox.Size = new Size(150, 100);
            inputTextBox.Multiline = true; // Allows for multiple lines of text

            // --- The List View with Checkboxes ---
            mainListView = new CheckedListBox();
            mainListView.Location = new Point(190, 40);
            mainListView.Size = new Size(170, 300);

            // --- Add Button ---
            addButton = new Button();
            addButton.Text = "Add";
            addButton.Location = new Point(40, 360);
            addButton.Size = new Size(100, 35);
            addButton.Click += new EventHandler(addButton_Click);

            // --- Clear (Selected) Button ---
            clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(150, 360);
            clearButton.Size = new Size(100, 35);
            clearButton.Click += new EventHandler(clearButton_Click);

            // --- Delete All Button ---
            deleteAllButton = new Button();
            deleteAllButton.Text = "Delete All";
            deleteAllButton.Location = new Point(260, 360);
            deleteAllButton.Size = new Size(100, 35);
            deleteAllButton.Click += new EventHandler(deleteAllButton_Click);

            // --- Exit Button ---
            exitButton = new Button();
            exitButton.Text = "Exit";
            exitButton.Location = new Point(150, 410);
            exitButton.Size = new Size(100, 35);
            exitButton.Click += new EventHandler(exitButton_Click);

            // --- Add all the created controls to the form's window ---
            this.Controls.Add(inputLabel);
            this.Controls.Add(inputTextBox);
            this.Controls.Add(mainListView);
            this.Controls.Add(addButton);
            this.Controls.Add(clearButton);
            this.Controls.Add(deleteAllButton);
            this.Controls.Add(exitButton);
        }

        // --- Event Handlers for Buttons (What they do when clicked) ---

        private void addButton_Click(object sender, EventArgs e)
        {
            string textToAdd = inputTextBox.Text.Trim(); // Get text and remove whitespace
            if (!string.IsNullOrEmpty(textToAdd))
            {
                mainListView.Items.Add(textToAdd); // Add to list
                inputTextBox.Clear(); // Clear the textbox for the next entry
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // This is the safest way to remove items from a list you're looping through.
            // Loop backwards, so removing an item doesn't mess up the index of the next ones.
            for (int i = mainListView.Items.Count - 1; i >= 0; i--)
            {
                if (mainListView.GetItemChecked(i))
                {
                    mainListView.Items.RemoveAt(i);
                }
            }
        }

        private void deleteAllButton_Click(object sender, EventArgs e)
        {
            mainListView.Items.Clear(); // Simply clear all items
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close(); // Closes the application
        }
    }
}