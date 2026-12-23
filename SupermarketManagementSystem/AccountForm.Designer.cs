namespace SupermarketManagementSystem
{
    partial class AccountForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panelAddCard = new System.Windows.Forms.Panel();
            this.btnAddAccount = new System.Windows.Forms.Button();
            this.txtAddPassword = new System.Windows.Forms.TextBox();
            this.lblAddPassword = new System.Windows.Forms.Label();
            this.txtAddUserName = new System.Windows.Forms.TextBox();
            this.lblAddUserName = new System.Windows.Forms.Label();
            this.txtAddUserId = new System.Windows.Forms.TextBox();
            this.lblAddUserId = new System.Windows.Forms.Label();
            this.lblAddSection = new System.Windows.Forms.Label();
            this.panelAddAccent = new System.Windows.Forms.Panel();
            this.panelManageCard = new System.Windows.Forms.Panel();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.panelSectionLine = new System.Windows.Forms.Panel();
            this.txtSearchPassword = new System.Windows.Forms.TextBox();
            this.lblSearchPassword = new System.Windows.Forms.Label();
            this.txtSearchUserName = new System.Windows.Forms.TextBox();
            this.lblSearchUserName = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchUserId = new System.Windows.Forms.TextBox();
            this.lblSearchUserId = new System.Windows.Forms.Label();
            this.lblManageSection = new System.Windows.Forms.Label();
            this.panelManageAccent = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.panelAddCard.SuspendLayout();
            this.panelManageCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.panelHeader.Controls.Add(this.lblHeaderSubtitle);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(860, 68);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 40);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(441, 20);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Create new accounts or search, update, and remove existing users";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 10);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(267, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Account Management";
            // 
            // panelAddCard
            // 
            this.panelAddCard.BackColor = System.Drawing.Color.White;
            this.panelAddCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAddCard.Controls.Add(this.btnAddAccount);
            this.panelAddCard.Controls.Add(this.txtAddPassword);
            this.panelAddCard.Controls.Add(this.lblAddPassword);
            this.panelAddCard.Controls.Add(this.txtAddUserName);
            this.panelAddCard.Controls.Add(this.lblAddUserName);
            this.panelAddCard.Controls.Add(this.txtAddUserId);
            this.panelAddCard.Controls.Add(this.lblAddUserId);
            this.panelAddCard.Controls.Add(this.lblAddSection);
            this.panelAddCard.Controls.Add(this.panelAddAccent);
            this.panelAddCard.Location = new System.Drawing.Point(24, 88);
            this.panelAddCard.Name = "panelAddCard";
            this.panelAddCard.Size = new System.Drawing.Size(310, 348);
            this.panelAddCard.TabIndex = 1;
            this.panelAddCard.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAddCard_Paint);
            // 
            // btnAddAccount
            // 
            this.btnAddAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnAddAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAccount.FlatAppearance.BorderSize = 0;
            this.btnAddAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddAccount.ForeColor = System.Drawing.Color.White;
            this.btnAddAccount.Location = new System.Drawing.Point(20, 270);
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.Size = new System.Drawing.Size(268, 42);
            this.btnAddAccount.TabIndex = 8;
            this.btnAddAccount.Text = "Add Account";
            this.btnAddAccount.UseVisualStyleBackColor = false;
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // txtAddPassword
            // 
            this.txtAddPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtAddPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddPassword.Location = new System.Drawing.Point(20, 207);
            this.txtAddPassword.Name = "txtAddPassword";
            this.txtAddPassword.PasswordChar = '*';
            this.txtAddPassword.Size = new System.Drawing.Size(268, 30);
            this.txtAddPassword.TabIndex = 7;
            // 
            // lblAddPassword
            // 
            this.lblAddPassword.AutoSize = true;
            this.lblAddPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAddPassword.Location = new System.Drawing.Point(20, 184);
            this.lblAddPassword.Name = "lblAddPassword";
            this.lblAddPassword.Size = new System.Drawing.Size(82, 21);
            this.lblAddPassword.TabIndex = 6;
            this.lblAddPassword.Text = "Password";
            // 
            // txtAddUserName
            // 
            this.txtAddUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtAddUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddUserName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddUserName.Location = new System.Drawing.Point(20, 144);
            this.txtAddUserName.Name = "txtAddUserName";
            this.txtAddUserName.Size = new System.Drawing.Size(268, 30);
            this.txtAddUserName.TabIndex = 5;
            // 
            // lblAddUserName
            // 
            this.lblAddUserName.AutoSize = true;
            this.lblAddUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAddUserName.Location = new System.Drawing.Point(20, 121);
            this.lblAddUserName.Name = "lblAddUserName";
            this.lblAddUserName.Size = new System.Drawing.Size(94, 21);
            this.lblAddUserName.TabIndex = 4;
            this.lblAddUserName.Text = "User Name";
            // 
            // txtAddUserId
            // 
            this.txtAddUserId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtAddUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddUserId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddUserId.Location = new System.Drawing.Point(20, 81);
            this.txtAddUserId.Name = "txtAddUserId";

            this.txtAddUserId.Size = new System.Drawing.Size(268, 30);
            this.txtAddUserId.TabIndex = 3;

            // 
            // lblAddUserId
            // 
            this.lblAddUserId.AutoSize = true;
            this.lblAddUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddUserId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAddUserId.Location = new System.Drawing.Point(20, 58);
            this.lblAddUserId.Name = "lblAddUserId";
            this.lblAddUserId.Size = new System.Drawing.Size(118, 21);
            this.lblAddUserId.TabIndex = 2;
            this.lblAddUserId.Text = "User ID";
            // 
            // lblAddSection
            // 
            this.lblAddSection.AutoSize = true;
            this.lblAddSection.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblAddSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAddSection.Location = new System.Drawing.Point(20, 18);
            this.lblAddSection.Name = "lblAddSection";
            this.lblAddSection.Size = new System.Drawing.Size(193, 25);
            this.lblAddSection.TabIndex = 1;
            this.lblAddSection.Text = "Create New Account";
            // 
            // panelAddAccent
            // 
            this.panelAddAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.panelAddAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAddAccent.Location = new System.Drawing.Point(0, 0);
            this.panelAddAccent.Name = "panelAddAccent";
            this.panelAddAccent.Size = new System.Drawing.Size(308, 4);
            this.panelAddAccent.TabIndex = 0;
            // 
            // panelManageCard
            // 
            this.panelManageCard.BackColor = System.Drawing.Color.White;
            this.panelManageCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelManageCard.Controls.Add(this.btnClearForm);
            this.panelManageCard.Controls.Add(this.btnDelete);
            this.panelManageCard.Controls.Add(this.btnUpdate);
            this.panelManageCard.Controls.Add(this.txtConfirmPassword);
            this.panelManageCard.Controls.Add(this.lblConfirm);
            this.panelManageCard.Controls.Add(this.txtNewPassword);
            this.panelManageCard.Controls.Add(this.lblNewPassword);
            this.panelManageCard.Controls.Add(this.panelSectionLine);
            this.panelManageCard.Controls.Add(this.txtSearchPassword);
            this.panelManageCard.Controls.Add(this.lblSearchPassword);
            this.panelManageCard.Controls.Add(this.txtSearchUserName);
            this.panelManageCard.Controls.Add(this.lblSearchUserName);
            this.panelManageCard.Controls.Add(this.btnSearch);
            this.panelManageCard.Controls.Add(this.txtSearchUserId);
            this.panelManageCard.Controls.Add(this.lblSearchUserId);
            this.panelManageCard.Controls.Add(this.lblManageSection);
            this.panelManageCard.Controls.Add(this.panelManageAccent);
            this.panelManageCard.Location = new System.Drawing.Point(354, 88);
            this.panelManageCard.Name = "panelManageCard";
            this.panelManageCard.Size = new System.Drawing.Size(482, 348);
            this.panelManageCard.TabIndex = 2;
            // 
            // btnClearForm
            // 
            this.btnClearForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClearForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearForm.FlatAppearance.BorderSize = 0;
            this.btnClearForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClearForm.Location = new System.Drawing.Point(345, 288);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(115, 34);
            this.btnClearForm.TabIndex = 16;
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.UseVisualStyleBackColor = false;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(345, 244);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(115, 34);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(345, 200);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(115, 34);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(20, 283);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '*';
            this.txtConfirmPassword.Size = new System.Drawing.Size(310, 30);
            this.txtConfirmPassword.TabIndex = 13;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblConfirm.Location = new System.Drawing.Point(20, 260);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(148, 21);
            this.lblConfirm.TabIndex = 12;
            this.lblConfirm.Text = "Confirm Password";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewPassword.Location = new System.Drawing.Point(20, 219);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '*';
            this.txtNewPassword.Size = new System.Drawing.Size(310, 30);
            this.txtNewPassword.TabIndex = 11;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNewPassword.Location = new System.Drawing.Point(20, 196);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(121, 21);
            this.lblNewPassword.TabIndex = 10;
            this.lblNewPassword.Text = "New Password";
            // 
            // panelSectionLine
            // 
            this.panelSectionLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelSectionLine.Location = new System.Drawing.Point(20, 178);
            this.panelSectionLine.Name = "panelSectionLine";
            this.panelSectionLine.Size = new System.Drawing.Size(440, 1);
            this.panelSectionLine.TabIndex = 9;
            // 
            // txtSearchPassword
            // 
            this.txtSearchPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSearchPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchPassword.Location = new System.Drawing.Point(120, 132);
            this.txtSearchPassword.Name = "txtSearchPassword";
            this.txtSearchPassword.PasswordChar = '*';
            this.txtSearchPassword.Size = new System.Drawing.Size(210, 30);
            this.txtSearchPassword.TabIndex = 8;
            // 
            // lblSearchPassword
            // 
            this.lblSearchPassword.AutoSize = true;
            this.lblSearchPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearchPassword.Location = new System.Drawing.Point(20, 136);
            this.lblSearchPassword.Name = "lblSearchPassword";
            this.lblSearchPassword.Size = new System.Drawing.Size(82, 21);
            this.lblSearchPassword.TabIndex = 7;
            this.lblSearchPassword.Text = "Password";
            // 
            // txtSearchUserName
            // 
            this.txtSearchUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSearchUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchUserName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchUserName.Location = new System.Drawing.Point(120, 93);
            this.txtSearchUserName.Name = "txtSearchUserName";
            this.txtSearchUserName.Size = new System.Drawing.Size(210, 30);
            this.txtSearchUserName.TabIndex = 6;
            // 
            // lblSearchUserName
            // 
            this.lblSearchUserName.AutoSize = true;
            this.lblSearchUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearchUserName.Location = new System.Drawing.Point(20, 97);
            this.lblSearchUserName.Name = "lblSearchUserName";
            this.lblSearchUserName.Size = new System.Drawing.Size(94, 21);
            this.lblSearchUserName.TabIndex = 5;
            this.lblSearchUserName.Text = "User Name";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(345, 53);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(115, 31);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchUserId
            // 
            this.txtSearchUserId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSearchUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchUserId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchUserId.Location = new System.Drawing.Point(120, 54);
            this.txtSearchUserId.Name = "txtSearchUserId";
            this.txtSearchUserId.Size = new System.Drawing.Size(210, 30);
            this.txtSearchUserId.TabIndex = 3;
            // 
            // lblSearchUserId
            // 
            this.lblSearchUserId.AutoSize = true;
            this.lblSearchUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchUserId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearchUserId.Location = new System.Drawing.Point(20, 58);
            this.lblSearchUserId.Name = "lblSearchUserId";
            this.lblSearchUserId.Size = new System.Drawing.Size(65, 21);
            this.lblSearchUserId.TabIndex = 2;
            this.lblSearchUserId.Text = "User ID";
            // 
            // lblManageSection
            // 
            this.lblManageSection.AutoSize = true;
            this.lblManageSection.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblManageSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblManageSection.Location = new System.Drawing.Point(20, 18);
            this.lblManageSection.Name = "lblManageSection";
            this.lblManageSection.Size = new System.Drawing.Size(248, 25);
            this.lblManageSection.TabIndex = 1;
            this.lblManageSection.Text = "Search && Manage Account";
            // 
            // panelManageAccent
            // 
            this.panelManageAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.panelManageAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelManageAccent.Location = new System.Drawing.Point(0, 0);
            this.panelManageAccent.Name = "panelManageAccent";
            this.panelManageAccent.Size = new System.Drawing.Size(480, 4);
            this.panelManageAccent.TabIndex = 0;
            // 
            // AccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(860, 460);
            this.Controls.Add(this.panelManageCard);
            this.Controls.Add(this.panelAddCard);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account Management - Supermarket Management System";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelAddCard.ResumeLayout(false);
            this.panelAddCard.PerformLayout();
            this.panelManageCard.ResumeLayout(false);
            this.panelManageCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel panelAddCard;
        private System.Windows.Forms.Panel panelAddAccent;
        private System.Windows.Forms.Label lblAddSection;
        private System.Windows.Forms.Label lblAddUserId;
        private System.Windows.Forms.TextBox txtAddUserId;
        private System.Windows.Forms.Label lblAddUserName;
        private System.Windows.Forms.TextBox txtAddUserName;
        private System.Windows.Forms.Label lblAddPassword;
        private System.Windows.Forms.TextBox txtAddPassword;
        private System.Windows.Forms.Button btnAddAccount;
        private System.Windows.Forms.Panel panelManageCard;
        private System.Windows.Forms.Panel panelManageAccent;
        private System.Windows.Forms.Label lblManageSection;
        private System.Windows.Forms.Label lblSearchUserId;
        private System.Windows.Forms.TextBox txtSearchUserId;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblSearchUserName;
        private System.Windows.Forms.TextBox txtSearchUserName;
        private System.Windows.Forms.Label lblSearchPassword;
        private System.Windows.Forms.TextBox txtSearchPassword;
        private System.Windows.Forms.Panel panelSectionLine;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClearForm;
    }
}