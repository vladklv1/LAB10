namespace LAB10
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelName1 = new Label();
            textBoxName = new TextBox();
            labelAge1 = new Label();
            textBoxAge = new TextBox();
            labelEvent1 = new Label();
            comboBoxEvent = new ComboBox();
            radioButtonInPerson = new RadioButton();
            radioButtonOnline = new RadioButton();
            checkBoxNotifications = new CheckBox();
            buttonSubmit = new Button();
            buttonClear = new Button();
            labelResult = new Label();
            SuspendLayout();
            // 
            // labelName1
            // 
            labelName1.AutoSize = true;
            labelName1.Location = new Point(152, 154);
            labelName1.Name = "labelName1";
            labelName1.Size = new Size(81, 20);
            labelName1.TabIndex = 0;
            labelName1.Text = "Ваше имя:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(91, 217);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(125, 27);
            textBoxName.TabIndex = 1;
            // 
            // labelAge1
            // 
            labelAge1.AutoSize = true;
            labelAge1.Location = new Point(338, 188);
            labelAge1.Name = "labelAge1";
            labelAge1.Size = new Size(67, 20);
            labelAge1.TabIndex = 2;
            labelAge1.Text = "Возраст:";
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(142, 72);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(125, 27);
            textBoxAge.TabIndex = 3;
            // 
            // labelEvent1
            // 
            labelEvent1.AutoSize = true;
            labelEvent1.Location = new Point(399, 347);
            labelEvent1.Name = "labelEvent1";
            labelEvent1.Size = new Size(109, 20);
            labelEvent1.TabIndex = 4;
            labelEvent1.Text = "Мероприятие:";
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Location = new Point(417, 107);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(151, 28);
            comboBoxEvent.TabIndex = 5;
            // 
            // radioButtonInPerson
            // 
            radioButtonInPerson.AutoSize = true;
            radioButtonInPerson.Location = new Point(134, 329);
            radioButtonInPerson.Name = "radioButtonInPerson";
            radioButtonInPerson.Size = new Size(67, 24);
            radioButtonInPerson.TabIndex = 6;
            radioButtonInPerson.TabStop = true;
            radioButtonInPerson.Text = "Очно";
            radioButtonInPerson.UseVisualStyleBackColor = true;
            // 
            // radioButtonOnline
            // 
            radioButtonOnline.AutoSize = true;
            radioButtonOnline.Location = new Point(395, 236);
            radioButtonOnline.Name = "radioButtonOnline";
            radioButtonOnline.Size = new Size(84, 24);
            radioButtonOnline.TabIndex = 7;
            radioButtonOnline.TabStop = true;
            radioButtonOnline.Text = "Онлайн";
            radioButtonOnline.UseVisualStyleBackColor = true;
            // 
            // checkBoxNotifications
            // 
            checkBoxNotifications.AutoSize = true;
            checkBoxNotifications.Location = new Point(282, 316);
            checkBoxNotifications.Name = "checkBoxNotifications";
            checkBoxNotifications.Size = new Size(193, 24);
            checkBoxNotifications.TabIndex = 8;
            checkBoxNotifications.Text = "Получать уведомления";
            checkBoxNotifications.UseVisualStyleBackColor = true;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(326, 34);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(153, 29);
            buttonSubmit.TabIndex = 9;
            buttonSubmit.Text = "Отправить анкету";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(505, 197);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(94, 29);
            buttonClear.TabIndex = 10;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(274, 253);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(50, 20);
            labelResult.TabIndex = 11;
            labelResult.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult);
            Controls.Add(buttonClear);
            Controls.Add(buttonSubmit);
            Controls.Add(checkBoxNotifications);
            Controls.Add(radioButtonOnline);
            Controls.Add(radioButtonInPerson);
            Controls.Add(comboBoxEvent);
            Controls.Add(labelEvent1);
            Controls.Add(textBoxAge);
            Controls.Add(labelAge1);
            Controls.Add(textBoxName);
            Controls.Add(labelName1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName1;
        private TextBox textBoxName;
        private Label labelAge1;
        private TextBox textBoxAge;
        private Label labelEvent1;
        private ComboBox comboBoxEvent;
        private RadioButton radioButtonInPerson;
        private RadioButton radioButtonOnline;
        private CheckBox checkBoxNotifications;
        private Button buttonSubmit;
        private Button buttonClear;
        private Label labelResult;
    }
}
