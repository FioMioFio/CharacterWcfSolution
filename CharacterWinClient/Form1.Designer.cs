namespace CharacterWinClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.ListBox listBoxCharacters;
        private System.Windows.Forms.Button btnLoadFromDB;
        private System.Windows.Forms.TextBox txtNewCharacter;
        private System.Windows.Forms.Button btnAddToDB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.listBoxCharacters = new System.Windows.Forms.ListBox();
            this.btnLoadFromDB = new System.Windows.Forms.Button();
            this.txtNewCharacter = new System.Windows.Forms.TextBox();
            this.btnAddToDB = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // richTextBox1
            this.richTextBox1.Location = new System.Drawing.Point(20, 40);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(400, 250);
            this.richTextBox1.TabIndex = 0;

            // btnLoadFile
            this.btnLoadFile.Location = new System.Drawing.Point(20, 300);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(150, 40);
            this.btnLoadFile.TabIndex = 1;
            this.btnLoadFile.Text = "Загрузить из файла";
            this.btnLoadFile.UseVisualStyleBackColor = true;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);

            // btnSaveFile
            this.btnSaveFile.Location = new System.Drawing.Point(180, 300);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(150, 40);
            this.btnSaveFile.TabIndex = 2;
            this.btnSaveFile.Text = "Сохранить в файл";
            this.btnSaveFile.UseVisualStyleBackColor = true;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);

            // listBoxCharacters
            this.listBoxCharacters.FormattingEnabled = true;
            this.listBoxCharacters.Location = new System.Drawing.Point(450, 40);
            this.listBoxCharacters.Name = "listBoxCharacters";
            this.listBoxCharacters.Size = new System.Drawing.Size(250, 251);
            this.listBoxCharacters.TabIndex = 3;

            // btnLoadFromDB
            this.btnLoadFromDB.Location = new System.Drawing.Point(450, 300);
            this.btnLoadFromDB.Name = "btnLoadFromDB";
            this.btnLoadFromDB.Size = new System.Drawing.Size(250, 40);
            this.btnLoadFromDB.TabIndex = 4;
            this.btnLoadFromDB.Text = "Загрузить из БД";
            this.btnLoadFromDB.UseVisualStyleBackColor = true;
            this.btnLoadFromDB.Click += new System.EventHandler(this.btnLoadFromDB_Click);

            // txtNewCharacter
            this.txtNewCharacter.Location = new System.Drawing.Point(450, 380);
            this.txtNewCharacter.Name = "txtNewCharacter";
            this.txtNewCharacter.Size = new System.Drawing.Size(170, 20);
            this.txtNewCharacter.TabIndex = 5;

            // btnAddToDB
            this.btnAddToDB.Location = new System.Drawing.Point(630, 380);
            this.btnAddToDB.Name = "btnAddToDB";
            this.btnAddToDB.Size = new System.Drawing.Size(70, 23);
            this.btnAddToDB.TabIndex = 6;
            this.btnAddToDB.Text = "Добавить";
            this.btnAddToDB.UseVisualStyleBackColor = true;
            this.btnAddToDB.Click += new System.EventHandler(this.btnAddToDB_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(17, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "КТ 4: Работа с файлами";

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(447, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "КТ 5: База данных";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(447, 360);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "КТ 6: Добавить нового героя:";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 421);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAddToDB);
            this.Controls.Add(this.txtNewCharacter);
            this.Controls.Add(this.btnLoadFromDB);
            this.Controls.Add(this.listBoxCharacters);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Form1";
            this.Text = "WCF Клиент";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}