<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDeshboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeshboard))
        Me.btnHalder = New System.Windows.Forms.Button()
        Me.Panel_Main = New System.Windows.Forms.Panel()
        Me.Panel_Out = New System.Windows.Forms.Panel()
        Me.lblNet = New System.Windows.Forms.Label()
        Me.lblConnection = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BtnExit = New System.Windows.Forms.Button()
        Me.BtnSetting = New System.Windows.Forms.Button()
        Me.btnAccounting = New System.Windows.Forms.Button()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.btnPurchase = New System.Windows.Forms.Button()
        Me.btnSale = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.lblSfVr = New System.Windows.Forms.Label()
        Me.lblDfStore = New System.Windows.Forms.Label()
        Me.btnItemReg = New System.Windows.Forms.Button()
        Me.btnBonus = New System.Windows.Forms.Button()
        Me.pnlTypeSection = New System.Windows.Forms.Panel()
        Me.lblSalerName = New System.Windows.Forms.Label()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnConnection = New System.Windows.Forms.Button()
        Me.lblChatPlus = New System.Windows.Forms.Label()
        Me.btnChat = New System.Windows.Forms.Button()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.DgvRptPrint = New System.Windows.Forms.DataGridView()
        Me.pnlTypeSection.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnHalder
        '
        Me.btnHalder.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHalder.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnHalder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHalder.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHalder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHalder.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnHalder.ForeColor = System.Drawing.Color.White
        Me.btnHalder.Location = New System.Drawing.Point(169, 0)
        Me.btnHalder.Name = "btnHalder"
        Me.btnHalder.Size = New System.Drawing.Size(1095, 32)
        Me.btnHalder.TabIndex = 3179
        Me.btnHalder.Text = "Excellent POS"
        Me.btnHalder.UseVisualStyleBackColor = False
        Me.btnHalder.Visible = False
        '
        'Panel_Main
        '
        Me.Panel_Main.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Main.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel_Main.Location = New System.Drawing.Point(169, 30)
        Me.Panel_Main.Name = "Panel_Main"
        Me.Panel_Main.Size = New System.Drawing.Size(1095, 633)
        Me.Panel_Main.TabIndex = 3185
        '
        'Panel_Out
        '
        Me.Panel_Out.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel_Out.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel_Out.Location = New System.Drawing.Point(0, 664)
        Me.Panel_Out.Name = "Panel_Out"
        Me.Panel_Out.Size = New System.Drawing.Size(1264, 65)
        Me.Panel_Out.TabIndex = 3186
        '
        'lblNet
        '
        Me.lblNet.AutoSize = True
        Me.lblNet.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblNet.ForeColor = System.Drawing.Color.White
        Me.lblNet.Location = New System.Drawing.Point(2, 3)
        Me.lblNet.Name = "lblNet"
        Me.lblNet.Size = New System.Drawing.Size(0, 21)
        Me.lblNet.TabIndex = 3198
        '
        'lblConnection
        '
        Me.lblConnection.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblConnection.BackColor = System.Drawing.Color.White
        Me.lblConnection.ForeColor = System.Drawing.Color.Red
        Me.lblConnection.Location = New System.Drawing.Point(8, 639)
        Me.lblConnection.Name = "lblConnection"
        Me.lblConnection.Size = New System.Drawing.Size(139, 21)
        Me.lblConnection.TabIndex = 3199
        Me.lblConnection.Text = "No internet connection..."
        Me.lblConnection.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblConnection.Visible = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 10000
        '
        'BtnExit
        '
        Me.BtnExit.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.BtnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnExit.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.BtnExit.ForeColor = System.Drawing.Color.White
        Me.BtnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnExit.Location = New System.Drawing.Point(84, 627)
        Me.BtnExit.Name = "BtnExit"
        Me.BtnExit.Size = New System.Drawing.Size(79, 22)
        Me.BtnExit.TabIndex = 3184
        Me.BtnExit.Text = "ဆိုင်ပိတ်ရန်"
        Me.BtnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnExit.UseVisualStyleBackColor = False
        Me.BtnExit.Visible = False
        '
        'BtnSetting
        '
        Me.BtnSetting.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.BtnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSetting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.BtnSetting.ForeColor = System.Drawing.Color.White
        Me.BtnSetting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnSetting.Location = New System.Drawing.Point(4, 474)
        Me.BtnSetting.Name = "BtnSetting"
        Me.BtnSetting.Size = New System.Drawing.Size(161, 60)
        Me.BtnSetting.TabIndex = 3183
        Me.BtnSetting.Text = "Setting"
        Me.BtnSetting.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnSetting.UseVisualStyleBackColor = False
        '
        'btnAccounting
        '
        Me.btnAccounting.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnAccounting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAccounting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAccounting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAccounting.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnAccounting.ForeColor = System.Drawing.Color.White
        Me.btnAccounting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAccounting.Location = New System.Drawing.Point(4, 356)
        Me.btnAccounting.Name = "btnAccounting"
        Me.btnAccounting.Size = New System.Drawing.Size(161, 60)
        Me.btnAccounting.TabIndex = 3182
        Me.btnAccounting.Text = "ငွေစာရင်း"
        Me.btnAccounting.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAccounting.UseVisualStyleBackColor = False
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnBalance.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBalance.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBalance.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBalance.ForeColor = System.Drawing.Color.White
        Me.btnBalance.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBalance.Location = New System.Drawing.Point(4, 415)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(161, 60)
        Me.btnBalance.TabIndex = 3181
        Me.btnBalance.Text = "မှတ်တမ်းများ"
        Me.btnBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBalance.UseVisualStyleBackColor = False
        '
        'btnPurchase
        '
        Me.btnPurchase.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnPurchase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPurchase.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnPurchase.ForeColor = System.Drawing.Color.White
        Me.btnPurchase.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPurchase.Location = New System.Drawing.Point(4, 238)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(161, 60)
        Me.btnPurchase.TabIndex = 3178
        Me.btnPurchase.Text = "အဝယ်"
        Me.btnPurchase.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPurchase.UseVisualStyleBackColor = False
        '
        'btnSale
        '
        Me.btnSale.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSale.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnSale.ForeColor = System.Drawing.Color.White
        Me.btnSale.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSale.Location = New System.Drawing.Point(4, 179)
        Me.btnSale.Name = "btnSale"
        Me.btnSale.Size = New System.Drawing.Size(161, 60)
        Me.btnSale.TabIndex = 3177
        Me.btnSale.Text = "အရောင်း"
        Me.btnSale.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSale.UseVisualStyleBackColor = False
        '
        'btnHome
        '
        Me.btnHome.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHome.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHome.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnHome.ForeColor = System.Drawing.Color.White
        Me.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHome.Location = New System.Drawing.Point(4, 120)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(161, 60)
        Me.btnHome.TabIndex = 3175
        Me.btnHome.Text = "ဆိုင်"
        Me.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnHome.UseVisualStyleBackColor = False
        '
        'lblSfVr
        '
        Me.lblSfVr.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblSfVr.ForeColor = System.Drawing.Color.Black
        Me.lblSfVr.Location = New System.Drawing.Point(4, 639)
        Me.lblSfVr.Name = "lblSfVr"
        Me.lblSfVr.Size = New System.Drawing.Size(159, 22)
        Me.lblSfVr.TabIndex = 3204
        Me.lblSfVr.Text = "Standard Edition"
        Me.lblSfVr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblSfVr.Visible = False
        '
        'lblDfStore
        '
        Me.lblDfStore.AutoSize = True
        Me.lblDfStore.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.lblDfStore.ForeColor = System.Drawing.SystemColors.Control
        Me.lblDfStore.Location = New System.Drawing.Point(5, 7)
        Me.lblDfStore.Name = "lblDfStore"
        Me.lblDfStore.Size = New System.Drawing.Size(0, 21)
        Me.lblDfStore.TabIndex = 3205
        '
        'btnItemReg
        '
        Me.btnItemReg.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnItemReg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemReg.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnItemReg.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnItemReg.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnItemReg.ForeColor = System.Drawing.Color.White
        Me.btnItemReg.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnItemReg.Location = New System.Drawing.Point(4, 297)
        Me.btnItemReg.Name = "btnItemReg"
        Me.btnItemReg.Size = New System.Drawing.Size(161, 60)
        Me.btnItemReg.TabIndex = 3207
        Me.btnItemReg.Text = "ကုန်ပစ္စည်း"
        Me.btnItemReg.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnItemReg.UseVisualStyleBackColor = False
        '
        'btnBonus
        '
        Me.btnBonus.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnBonus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBonus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBonus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBonus.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.btnBonus.ForeColor = System.Drawing.Color.White
        Me.btnBonus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBonus.Location = New System.Drawing.Point(4, 533)
        Me.btnBonus.Name = "btnBonus"
        Me.btnBonus.Size = New System.Drawing.Size(161, 60)
        Me.btnBonus.TabIndex = 3208
        Me.btnBonus.Text = "Bonus"
        Me.btnBonus.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBonus.UseVisualStyleBackColor = False
        '
        'pnlTypeSection
        '
        Me.pnlTypeSection.Controls.Add(Me.lblSalerName)
        Me.pnlTypeSection.Controls.Add(Me.PictureBox3)
        Me.pnlTypeSection.Location = New System.Drawing.Point(5, 49)
        Me.pnlTypeSection.Name = "pnlTypeSection"
        Me.pnlTypeSection.Size = New System.Drawing.Size(158, 63)
        Me.pnlTypeSection.TabIndex = 3407
        '
        'lblSalerName
        '
        Me.lblSalerName.AutoSize = True
        Me.lblSalerName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblSalerName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalerName.Location = New System.Drawing.Point(36, 4)
        Me.lblSalerName.Name = "lblSalerName"
        Me.lblSalerName.Size = New System.Drawing.Size(111, 52)
        Me.lblSalerName.TabIndex = 3407
        Me.lblSalerName.Text = "အရောင်းဝန်ထမ်း" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ရွေးချယ်ရန်"
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.staff2
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox3.Location = New System.Drawing.Point(4, 4)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(26, 26)
        Me.PictureBox3.TabIndex = 3406
        Me.PictureBox3.TabStop = False
        '
        'btnConnection
        '
        Me.btnConnection.BackColor = System.Drawing.Color.Transparent
        Me.btnConnection.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.connect
        Me.btnConnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnConnection.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConnection.ForeColor = System.Drawing.Color.White
        Me.btnConnection.Location = New System.Drawing.Point(70, 13)
        Me.btnConnection.Name = "btnConnection"
        Me.btnConnection.Size = New System.Drawing.Size(26, 20)
        Me.btnConnection.TabIndex = 3413
        Me.btnConnection.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConnection.UseVisualStyleBackColor = False
        '
        'lblChatPlus
        '
        Me.lblChatPlus.AutoSize = True
        Me.lblChatPlus.BackColor = System.Drawing.Color.Red
        Me.lblChatPlus.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChatPlus.ForeColor = System.Drawing.Color.White
        Me.lblChatPlus.Location = New System.Drawing.Point(140, 0)
        Me.lblChatPlus.Name = "lblChatPlus"
        Me.lblChatPlus.Size = New System.Drawing.Size(0, 16)
        Me.lblChatPlus.TabIndex = 3415
        '
        'btnChat
        '
        Me.btnChat.BackColor = System.Drawing.Color.White
        Me.btnChat.BackgroundImage = Global.Ex.m.POS_PRO.My.Resources.Resources.chat1
        Me.btnChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnChat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChat.ForeColor = System.Drawing.Color.White
        Me.btnChat.Location = New System.Drawing.Point(126, 8)
        Me.btnChat.Name = "btnChat"
        Me.btnChat.Size = New System.Drawing.Size(26, 25)
        Me.btnChat.TabIndex = 3414
        Me.btnChat.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnChat.UseVisualStyleBackColor = False
        '
        'Timer2
        '
        Me.Timer2.Interval = 60000
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.lblStatus.ForeColor = System.Drawing.Color.Black
        Me.lblStatus.Location = New System.Drawing.Point(4, 596)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(159, 22)
        Me.lblStatus.TabIndex = 3416
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'DgvRptPrint
        '
        Me.DgvRptPrint.AllowUserToAddRows = False
        Me.DgvRptPrint.AllowUserToDeleteRows = False
        Me.DgvRptPrint.AllowUserToResizeColumns = False
        Me.DgvRptPrint.AllowUserToResizeRows = False
        Me.DgvRptPrint.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvRptPrint.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DgvRptPrint.Location = New System.Drawing.Point(9, 614)
        Me.DgvRptPrint.Name = "DgvRptPrint"
        Me.DgvRptPrint.RowHeadersVisible = False
        Me.DgvRptPrint.Size = New System.Drawing.Size(72, 22)
        Me.DgvRptPrint.TabIndex = 1
        Me.DgvRptPrint.Visible = False
        '
        'FrmDeshboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1264, 729)
        Me.Controls.Add(Me.DgvRptPrint)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblChatPlus)
        Me.Controls.Add(Me.btnChat)
        Me.Controls.Add(Me.btnConnection)
        Me.Controls.Add(Me.pnlTypeSection)
        Me.Controls.Add(Me.btnBonus)
        Me.Controls.Add(Me.btnItemReg)
        Me.Controls.Add(Me.lblDfStore)
        Me.Controls.Add(Me.lblSfVr)
        Me.Controls.Add(Me.lblNet)
        Me.Controls.Add(Me.Panel_Out)
        Me.Controls.Add(Me.BtnExit)
        Me.Controls.Add(Me.BtnSetting)
        Me.Controls.Add(Me.btnAccounting)
        Me.Controls.Add(Me.btnBalance)
        Me.Controls.Add(Me.btnHalder)
        Me.Controls.Add(Me.btnPurchase)
        Me.Controls.Add(Me.btnSale)
        Me.Controls.Add(Me.btnHome)
        Me.Controls.Add(Me.lblConnection)
        Me.Controls.Add(Me.Panel_Main)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmDeshboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EXCELLENT POS - PROFESSIONAL VERSION"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlTypeSection.ResumeLayout(False)
        Me.pnlTypeSection.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgvRptPrint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExit As Button
    Friend WithEvents BtnSetting As Button
    Friend WithEvents btnAccounting As Button
    Friend WithEvents btnBalance As Button
    Friend WithEvents btnHalder As Button
    Friend WithEvents btnPurchase As Button
    Friend WithEvents btnSale As Button
    Friend WithEvents btnHome As Button
    Friend WithEvents Panel_Main As Panel
    Friend WithEvents Panel_Out As Panel
    Friend WithEvents lblNet As Label
    Friend WithEvents lblConnection As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lblSfVr As Label
    Friend WithEvents lblDfStore As Label
    Friend WithEvents btnItemReg As Button
    Friend WithEvents btnBonus As Button
    Friend WithEvents pnlTypeSection As Panel
    Friend WithEvents lblSalerName As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnConnection As Button
    Friend WithEvents lblChatPlus As Label
    Friend WithEvents btnChat As Button
    Friend WithEvents Timer2 As Timer
    Friend WithEvents lblStatus As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents DgvRptPrint As DataGridView
End Class
