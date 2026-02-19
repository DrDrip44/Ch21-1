namespace ProductMaintenance;

partial class frmProductMaintenance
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
        btnGetProduct = new Button();
        txtProductCode = new TextBox();
        label1 = new Label();
        label2 = new Label();
        txtDescription = new TextBox();
        label3 = new Label();
        txtUnitPrice = new TextBox();
        label4 = new Label();
        txtOnHand = new TextBox();
        btnAdd = new Button();
        btnModify = new Button();
        btnDelete = new Button();
        btnExit = new Button();
        SuspendLayout();
        // 
        // btnGetProduct
        // 
        btnGetProduct.Location = new Point(228, 16);
        btnGetProduct.Margin = new Padding(2);
        btnGetProduct.Name = "btnGetProduct";
        btnGetProduct.Size = new Size(90, 24);
        btnGetProduct.TabIndex = 2;
        btnGetProduct.Text = "Get Product";
        btnGetProduct.UseVisualStyleBackColor = true;
        btnGetProduct.Click += btnGetProduct_Click;
        // 
        // txtProductCode
        // 
        txtProductCode.Location = new Point(131, 19);
        txtProductCode.Margin = new Padding(2);
        txtProductCode.Name = "txtProductCode";
        txtProductCode.Size = new Size(64, 23);
        txtProductCode.TabIndex = 1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(27, 21);
        label1.Margin = new Padding(2, 0, 2, 0);
        label1.Name = "label1";
        label1.Size = new Size(83, 15);
        label1.TabIndex = 0;
        label1.Text = "Product Code:";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(27, 71);
        label2.Margin = new Padding(2, 0, 2, 0);
        label2.Name = "label2";
        label2.Size = new Size(70, 15);
        label2.TabIndex = 3;
        label2.Text = "Description:";
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(131, 69);
        txtDescription.Margin = new Padding(2);
        txtDescription.Name = "txtDescription";
        txtDescription.ReadOnly = true;
        txtDescription.Size = new Size(311, 23);
        txtDescription.TabIndex = 4;
        txtDescription.TextChanged += txtDescription_TextChanged;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(27, 106);
        label3.Margin = new Padding(2, 0, 2, 0);
        label3.Name = "label3";
        label3.Size = new Size(61, 15);
        label3.TabIndex = 5;
        label3.Text = "Unit Price:";
        // 
        // txtUnitPrice
        // 
        txtUnitPrice.Location = new Point(131, 104);
        txtUnitPrice.Margin = new Padding(2);
        txtUnitPrice.Name = "txtUnitPrice";
        txtUnitPrice.ReadOnly = true;
        txtUnitPrice.Size = new Size(140, 23);
        txtUnitPrice.TabIndex = 6;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(27, 140);
        label4.Margin = new Padding(2, 0, 2, 0);
        label4.Name = "label4";
        label4.Size = new Size(58, 15);
        label4.TabIndex = 7;
        label4.Text = "On Hand:";
        // 
        // txtOnHand
        // 
        txtOnHand.Location = new Point(131, 139);
        txtOnHand.Margin = new Padding(2);
        txtOnHand.Name = "txtOnHand";
        txtOnHand.ReadOnly = true;
        txtOnHand.Size = new Size(140, 23);
        txtOnHand.TabIndex = 8;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(27, 182);
        btnAdd.Margin = new Padding(2);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 24);
        btnAdd.TabIndex = 9;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnModify
        // 
        btnModify.Location = new Point(135, 182);
        btnModify.Margin = new Padding(2);
        btnModify.Name = "btnModify";
        btnModify.Size = new Size(90, 24);
        btnModify.TabIndex = 10;
        btnModify.Text = "Modify";
        btnModify.UseVisualStyleBackColor = true;
        btnModify.Click += btnModify_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(243, 182);
        btnDelete.Margin = new Padding(2);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 24);
        btnDelete.TabIndex = 11;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(351, 182);
        btnExit.Margin = new Padding(2);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(90, 24);
        btnExit.TabIndex = 12;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // frmProductMaintenance
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnExit;
        ClientSize = new Size(468, 228);
        Controls.Add(btnExit);
        Controls.Add(btnDelete);
        Controls.Add(btnModify);
        Controls.Add(btnAdd);
        Controls.Add(label4);
        Controls.Add(txtOnHand);
        Controls.Add(label3);
        Controls.Add(txtUnitPrice);
        Controls.Add(label2);
        Controls.Add(txtDescription);
        Controls.Add(label1);
        Controls.Add(txtProductCode);
        Controls.Add(btnGetProduct);
        Margin = new Padding(2);
        Name = "frmProductMaintenance";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Product Maintenance";
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private Button btnGetProduct;
    private TextBox txtProductCode;
    private Label label1;
    private Label label2;
    private TextBox txtDescription;
    private Label label3;
    private TextBox txtUnitPrice;
    private Label label4;
    private TextBox txtOnHand;
    private Button btnAdd;
    private Button btnModify;
    private Button btnDelete;
    private Button btnExit;
}