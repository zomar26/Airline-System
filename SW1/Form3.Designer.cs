namespace SW1
{
    partial class Form3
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.aircraftsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.database2DataSet = new SW1.Database2DataSet();
            this.flightMangmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aircraftsTableAdapter = new SW1.Database2DataSetTableAdapters.AircraftsTableAdapter();
            this.tableAdapterManager = new SW1.Database2DataSetTableAdapters.TableAdapterManager();
            this.flightMangmentTableAdapter = new SW1.Database2DataSetTableAdapters.FlightMangmentTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.aircraftsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flightMangmentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(169, 97);
            this.button1.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 83);
            this.button1.TabIndex = 0;
            this.button1.Text = "Manage Aircraft";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.button3.Location = new System.Drawing.Point(169, 243);
            this.button3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(137, 87);
            this.button3.TabIndex = 6;
            this.button3.Text = "Manage flight";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Tahoma", 10F);
            this.button4.Location = new System.Drawing.Point(1066, 723);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(137, 72);
            this.button4.TabIndex = 7;
            this.button4.Text = "Manage Flights";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // aircraftsBindingSource
            // 
            this.aircraftsBindingSource.DataMember = "Aircrafts";
            this.aircraftsBindingSource.DataSource = this.database2DataSet;
            // 
            // database2DataSet
            // 
            this.database2DataSet.DataSetName = "Database2DataSet";
            this.database2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // flightMangmentBindingSource
            // 
            this.flightMangmentBindingSource.DataMember = "FlightMangment";
            this.flightMangmentBindingSource.DataSource = this.database2DataSet;
            // 
            // aircraftsTableAdapter
            // 
            this.aircraftsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AircraftsTableAdapter = this.aircraftsTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.FlightMangmentTableAdapter = this.flightMangmentTableAdapter;
            this.tableAdapterManager.UpdateOrder = SW1.Database2DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // flightMangmentTableAdapter
            // 
            this.flightMangmentTableAdapter.ClearBeforeFill = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 524);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Form3";
            this.Text = "Flight Management ";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.aircraftsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flightMangmentBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private Database2DataSet database2DataSet;
        private System.Windows.Forms.BindingSource aircraftsBindingSource;
        private Database2DataSetTableAdapters.AircraftsTableAdapter aircraftsTableAdapter;
        private Database2DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private Database2DataSetTableAdapters.FlightMangmentTableAdapter flightMangmentTableAdapter;
        private System.Windows.Forms.BindingSource flightMangmentBindingSource;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}