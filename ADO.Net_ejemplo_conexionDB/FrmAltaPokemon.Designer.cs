namespace ADO.Net_ejemplo_conexionDB
{
    partial class FrmAltaPokemon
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
            this.lblNroPok = new System.Windows.Forms.Label();
            this.lblNombrePok = new System.Windows.Forms.Label();
            this.lblDescriptPok = new System.Windows.Forms.Label();
            this.txtDescript = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtNro = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblDebilidad = new System.Windows.Forms.Label();
            this.CBXdebilidad = new System.Windows.Forms.ComboBox();
            this.CBXtipo = new System.Windows.Forms.ComboBox();
            this.txtImg = new System.Windows.Forms.TextBox();
            this.labelImg = new System.Windows.Forms.Label();
            this.ptbxPokemon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ptbxPokemon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNroPok
            // 
            this.lblNroPok.AutoSize = true;
            this.lblNroPok.Location = new System.Drawing.Point(74, 79);
            this.lblNroPok.Name = "lblNroPok";
            this.lblNroPok.Size = new System.Drawing.Size(47, 13);
            this.lblNroPok.TabIndex = 0;
            this.lblNroPok.Text = "Número:";
            // 
            // lblNombrePok
            // 
            this.lblNombrePok.AutoSize = true;
            this.lblNombrePok.Location = new System.Drawing.Point(74, 119);
            this.lblNombrePok.Name = "lblNombrePok";
            this.lblNombrePok.Size = new System.Drawing.Size(47, 13);
            this.lblNombrePok.TabIndex = 1;
            this.lblNombrePok.Text = "Nombre:";
            // 
            // lblDescriptPok
            // 
            this.lblDescriptPok.AutoSize = true;
            this.lblDescriptPok.Location = new System.Drawing.Point(55, 147);
            this.lblDescriptPok.Name = "lblDescriptPok";
            this.lblDescriptPok.Size = new System.Drawing.Size(66, 13);
            this.lblDescriptPok.TabIndex = 2;
            this.lblDescriptPok.Text = "Descripción:";
            // 
            // txtDescript
            // 
            this.txtDescript.Location = new System.Drawing.Point(130, 147);
            this.txtDescript.Name = "txtDescript";
            this.txtDescript.Size = new System.Drawing.Size(121, 20);
            this.txtDescript.TabIndex = 2;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(130, 112);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(121, 20);
            this.txtName.TabIndex = 1;
            // 
            // txtNro
            // 
            this.txtNro.Location = new System.Drawing.Point(130, 76);
            this.txtNro.Name = "txtNro";
            this.txtNro.Size = new System.Drawing.Size(121, 20);
            this.txtNro.TabIndex = 0;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(93, 271);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 6;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(176, 271);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(90, 207);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(31, 13);
            this.lblTipo.TabIndex = 8;
            this.lblTipo.Text = "Tipo:";
            // 
            // lblDebilidad
            // 
            this.lblDebilidad.AutoSize = true;
            this.lblDebilidad.Location = new System.Drawing.Point(67, 239);
            this.lblDebilidad.Name = "lblDebilidad";
            this.lblDebilidad.Size = new System.Drawing.Size(54, 13);
            this.lblDebilidad.TabIndex = 9;
            this.lblDebilidad.Text = "Debilidad:";
            // 
            // CBXdebilidad
            // 
            this.CBXdebilidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBXdebilidad.FormattingEnabled = true;
            this.CBXdebilidad.Location = new System.Drawing.Point(130, 231);
            this.CBXdebilidad.Name = "CBXdebilidad";
            this.CBXdebilidad.Size = new System.Drawing.Size(121, 21);
            this.CBXdebilidad.TabIndex = 5;
            // 
            // CBXtipo
            // 
            this.CBXtipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBXtipo.FormattingEnabled = true;
            this.CBXtipo.Location = new System.Drawing.Point(130, 204);
            this.CBXtipo.Name = "CBXtipo";
            this.CBXtipo.Size = new System.Drawing.Size(121, 21);
            this.CBXtipo.TabIndex = 4;
            // 
            // txtImg
            // 
            this.txtImg.Location = new System.Drawing.Point(130, 178);
            this.txtImg.Name = "txtImg";
            this.txtImg.Size = new System.Drawing.Size(121, 20);
            this.txtImg.TabIndex = 3;
            this.txtImg.Leave += new System.EventHandler(this.txtImg_Leave);
            // 
            // labelImg
            // 
            this.labelImg.AutoSize = true;
            this.labelImg.Location = new System.Drawing.Point(61, 178);
            this.labelImg.Name = "labelImg";
            this.labelImg.Size = new System.Drawing.Size(60, 13);
            this.labelImg.TabIndex = 13;
            this.labelImg.Text = "Url imagen:";
            // 
            // ptbxPokemon
            // 
            this.ptbxPokemon.Location = new System.Drawing.Point(267, 76);
            this.ptbxPokemon.Name = "ptbxPokemon";
            this.ptbxPokemon.Size = new System.Drawing.Size(208, 218);
            this.ptbxPokemon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbxPokemon.TabIndex = 14;
            this.ptbxPokemon.TabStop = false;
            // 
            // FrmAltaPokemon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 419);
            this.Controls.Add(this.ptbxPokemon);
            this.Controls.Add(this.labelImg);
            this.Controls.Add(this.txtImg);
            this.Controls.Add(this.CBXtipo);
            this.Controls.Add(this.CBXdebilidad);
            this.Controls.Add(this.lblDebilidad);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.txtNro);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtDescript);
            this.Controls.Add(this.lblDescriptPok);
            this.Controls.Add(this.lblNombrePok);
            this.Controls.Add(this.lblNroPok);
            this.Name = "FrmAltaPokemon";
            this.Text = "Nuevo Pokemon";
            this.Load += new System.EventHandler(this.FrmAltaPokemon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbxPokemon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNroPok;
        private System.Windows.Forms.Label lblNombrePok;
        private System.Windows.Forms.Label lblDescriptPok;
        private System.Windows.Forms.TextBox txtDescript;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtNro;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblDebilidad;
        private System.Windows.Forms.ComboBox CBXdebilidad;
        private System.Windows.Forms.ComboBox CBXtipo;
        private System.Windows.Forms.TextBox txtImg;
        private System.Windows.Forms.Label labelImg;
        private System.Windows.Forms.PictureBox ptbxPokemon;
    }
}