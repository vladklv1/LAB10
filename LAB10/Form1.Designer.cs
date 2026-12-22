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
            textBoxName = new TextBox();
            textBoxAge = new TextBox();
            comboBoxEvent = new ComboBox();
            radioInperson = new RadioButton();
            radioOnline = new RadioButton();
            buttonSend = new Button();
            labelResult = new Label();
            buttonClear = new Button();
            checkBoxNotifications = new CheckBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(12, 12);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(125, 27);
            textBoxName.TabIndex = 0;
            textBoxName.Text = "Введите имя";
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(12, 45);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(125, 27);
            textBoxAge.TabIndex = 1;
            textBoxAge.Text = "Введите возраст";
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Location = new Point(12, 106);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(196, 28);
            comboBoxEvent.TabIndex = 2;
            comboBoxEvent.Text = "Выберите мероприятие";
            // 
            // radioInperson
            // 
            radioInperson.AutoSize = true;
            radioInperson.Location = new Point(12, 152);
            radioInperson.Name = "radioInperson";
            radioInperson.Size = new Size(67, 24);
            radioInperson.TabIndex = 3;
            radioInperson.TabStop = true;
            radioInperson.Text = "Очно";
            radioInperson.UseVisualStyleBackColor = true;
            // 
            // radioOnline
            // 
            radioOnline.AutoSize = true;
            radioOnline.Location = new Point(124, 152);
            radioOnline.Name = "radioOnline";
            radioOnline.Size = new Size(84, 24);
            radioOnline.TabIndex = 4;
            radioOnline.TabStop = true;
            radioOnline.Text = "Онлайн";
            radioOnline.UseVisualStyleBackColor = true;
            // 
            // buttonSend
            // 
            buttonSend.Location = new Point(12, 251);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(94, 29);
            buttonSend.TabIndex = 5;
            buttonSend.Text = "Отправить";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(320, 304);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 20);
            labelResult.TabIndex = 6;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(135, 251);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(94, 29);
            buttonClear.TabIndex = 7;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // checkBoxNotifications
            // 
            checkBoxNotifications.AutoSize = true;
            checkBoxNotifications.Location = new Point(13, 197);
            checkBoxNotifications.Name = "checkBoxNotifications";
            checkBoxNotifications.Size = new Size(195, 24);
            checkBoxNotifications.TabIndex = 8;
            checkBoxNotifications.Text = "Включить уведомления";
            checkBoxNotifications.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(429, 152);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(117, 24);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "ChangeColor";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBox1);
            Controls.Add(checkBoxNotifications);
            Controls.Add(buttonClear);
            Controls.Add(labelResult);
            Controls.Add(buttonSend);
            Controls.Add(radioOnline);
            Controls.Add(radioInperson);
            Controls.Add(comboBoxEvent);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxName);
            Name = "Form1";
            Text = "Анкета участника мероприятия";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxAge;
        private ComboBox comboBoxEvent;
        private RadioButton radioInperson;
        private RadioButton radioOnline;
        private Button buttonSend;
        private Label labelResult;
        private Button buttonClear;
        private CheckBox checkBoxNotifications;
        private CheckBox checkBox1;
    }
}
