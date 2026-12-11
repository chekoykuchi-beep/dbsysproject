using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls.Client;

public class ClientProfileControl : UserControl
{
    private readonly TableLayoutPanel _root = new();
    private readonly TableLayoutPanel _headerLayout = new();
    private readonly TableLayoutPanel _headerTitle = new();
    private readonly Label _lblTitle = new();
    private readonly Label _lblSubtitle = new();
    private readonly SecondaryButton _btnRefresh = new();
    private readonly TableLayoutPanel _contentLayout = new();
    private readonly RoundedPanel _accountCard = new();
    private readonly TableLayoutPanel _accountLayout = new();
    private readonly RoundedPanel _avatar = new();
    private readonly Label _lblAvatar = new();
    private readonly Label _lblProfileName = new();
    private readonly StatusChip _roleChip = new();
    private readonly Label _lblEmail = new();
    private readonly Label _lblUserId = new();
    private readonly Label _lblOwnerId = new();
    private readonly Label _lblSupport = new();
    private readonly RoundedPanel _contactCard = new();
    private readonly TableLayoutPanel _contactLayout = new();
    private readonly Label _lblFirstNameValue = new();
    private readonly Label _lblLastNameValue = new();
    private readonly Label _lblPhoneValue = new();
    private readonly Label _lblContactEmailValue = new();
    private readonly Label _lblAddressValue = new();
    private readonly Label _lblContactNote = new();

    public ClientProfileControl()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        DoubleBuffered = true;
        Font = Theme.BodyFont;

        InitializeUi();
        Load += ClientProfileControl_Load;
    }

    private void InitializeUi()
    {
        _root.BackColor = Theme.PageBackground;
        _root.ColumnCount = 1;
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _root.Controls.Add(_headerLayout, 0, 0);
        _root.Controls.Add(_contentLayout, 0, 1);
        _root.Dock = DockStyle.Fill;
        _root.Margin = new Padding(0);
        _root.RowCount = 2;
        _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _root.Size = new Size(1050, 620);
        _root.Name = "rootLayout";

        _headerLayout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _headerLayout.AutoSize = true;
        _headerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerLayout.BackColor = Theme.PageBackground;
        _headerLayout.ColumnCount = 2;
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        _headerLayout.Controls.Add(_headerTitle, 0, 0);
        _headerLayout.Controls.Add(_btnRefresh, 1, 0);
        _headerLayout.Margin = new Padding(0, 0, 0, 12);
        _headerLayout.RowCount = 1;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerLayout.Size = new Size(1050, 62);
        _headerLayout.Name = "headerLayout";

        _headerTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _headerTitle.AutoSize = true;
        _headerTitle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerTitle.BackColor = Theme.PageBackground;
        _headerTitle.ColumnCount = 1;
        _headerTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerTitle.Controls.Add(_lblTitle, 0, 0);
        _headerTitle.Controls.Add(_lblSubtitle, 0, 1);
        _headerTitle.Margin = new Padding(0);
        _headerTitle.RowCount = 2;
        _headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerTitle.Size = new Size(930, 62);
        _headerTitle.Name = "headerTitle";

        _lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblTitle.AutoSize = true;
        _lblTitle.Font = Theme.PageTitleFont;
        _lblTitle.ForeColor = Theme.Text;
        _lblTitle.Margin = new Padding(0);
        _lblTitle.Text = "My Profile";
        _lblTitle.UseMnemonic = false;
        _lblTitle.Name = "lblTitle";

        _lblSubtitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblSubtitle.AutoSize = true;
        _lblSubtitle.Font = Theme.BodyFont;
        _lblSubtitle.ForeColor = Theme.MutedText;
        _lblSubtitle.Margin = new Padding(0, 2, 0, 0);
        _lblSubtitle.Text = "Your account and contact information.";
        _lblSubtitle.UseMnemonic = false;
        _lblSubtitle.Name = "lblSubtitle";

        _btnRefresh.Anchor = AnchorStyles.Right;
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderSize = 0;
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = Theme.ButtonFont;
        _btnRefresh.Margin = new Padding(0);
        _btnRefresh.MinimumSize = new Size(0, 38);
        _btnRefresh.Size = new Size(120, 38);
        _btnRefresh.Text = "Refresh";
        _btnRefresh.UseMnemonic = false;
        _btnRefresh.Name = "btnRefresh";
        _btnRefresh.Click += btnRefresh_Click;

        _contentLayout.ColumnCount = 2;
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        _contentLayout.Controls.Add(_accountCard, 0, 0);
        _contentLayout.Controls.Add(_contactCard, 1, 0);
        _contentLayout.Dock = DockStyle.Fill;
        _contentLayout.Margin = new Padding(0);
        _contentLayout.RowCount = 1;
        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _contentLayout.Size = new Size(1050, 546);
        _contentLayout.Name = "contentLayout";

        _accountCard.BackColor = Theme.CardBackground;
        _accountCard.BorderColor = Theme.Border;
        _accountCard.BorderWidth = 1;
        _accountCard.CornerRadius = 12;
        _accountCard.Controls.Add(_accountLayout);
        _accountCard.Dock = DockStyle.Fill;
        _accountCard.Margin = new Padding(0, 0, 12, 0);
        _accountCard.Padding = new Padding(20);
        _accountCard.Size = new Size(450, 546);
        _accountCard.Name = "cardAccount";

        _accountLayout.BackColor = Theme.CardBackground;
        _accountLayout.ColumnCount = 1;
        _accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _accountLayout.Controls.Add(_avatar, 0, 0);
        _accountLayout.Controls.Add(_lblProfileName, 0, 1);
        _accountLayout.Controls.Add(_roleChip, 0, 2);
        _accountLayout.Controls.Add(CreateCaption("Email"), 0, 3);
        _accountLayout.Controls.Add(_lblEmail, 0, 4);
        _accountLayout.Controls.Add(CreateCaption("User ID"), 0, 5);
        _accountLayout.Controls.Add(_lblUserId, 0, 6);
        _accountLayout.Controls.Add(CreateCaption("Owner ID"), 0, 7);
        _accountLayout.Controls.Add(_lblOwnerId, 0, 8);
        _accountLayout.Controls.Add(_lblSupport, 0, 9);
        _accountLayout.Dock = DockStyle.Fill;
        _accountLayout.Margin = new Padding(0);
        _accountLayout.RowCount = 10;
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _accountLayout.Size = new Size(410, 506);
        _accountLayout.Name = "accountLayout";

        _avatar.BackColor = Theme.Primary;
        _avatar.BorderWidth = 0;
        _avatar.CornerRadius = 16;
        _avatar.Margin = new Padding(0, 0, 0, 16);
        _avatar.Size = new Size(64, 64);
        _avatar.Name = "avatar";

        _lblAvatar.Dock = DockStyle.Fill;
        _lblAvatar.Font = Theme.CreateFont(20f, FontStyle.Bold);
        _lblAvatar.ForeColor = Color.White;
        _lblAvatar.Text = "—";
        _lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
        _lblAvatar.UseMnemonic = false;
        _lblAvatar.Name = "lblAvatar";
        _avatar.Controls.Add(_lblAvatar);

        _lblProfileName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblProfileName.AutoSize = true;
        _lblProfileName.Font = Theme.CreateFont(20f, FontStyle.Bold);
        _lblProfileName.ForeColor = Theme.Text;
        _lblProfileName.Margin = new Padding(0, 0, 0, 6);
        _lblProfileName.Text = "—";
        _lblProfileName.UseMnemonic = false;
        _lblProfileName.Name = "lblProfileName";

        _roleChip.Margin = new Padding(0, 0, 0, 22);
        _roleChip.Status = "Client";
        _roleChip.Name = "roleChip";

        _lblEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblEmail.AutoSize = true;
        _lblEmail.Font = Theme.BodyFont;
        _lblEmail.ForeColor = Theme.Text;
        _lblEmail.Margin = new Padding(0, 0, 0, 14);
        _lblEmail.Text = "—";
        _lblEmail.UseMnemonic = false;
        _lblEmail.Name = "lblEmail";

        _lblUserId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblUserId.AutoEllipsis = true;
        _lblUserId.Font = Theme.BodyFont;
        _lblUserId.ForeColor = Theme.Text;
        _lblUserId.Height = 22;
        _lblUserId.Margin = new Padding(0, 0, 0, 14);
        _lblUserId.Text = "—";
        _lblUserId.UseMnemonic = false;
        _lblUserId.Name = "lblUserId";

        _lblOwnerId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblOwnerId.AutoSize = true;
        _lblOwnerId.Font = Theme.BodyFont;
        _lblOwnerId.ForeColor = Theme.Text;
        _lblOwnerId.Margin = new Padding(0, 0, 0, 20);
        _lblOwnerId.Text = "—";
        _lblOwnerId.UseMnemonic = false;
        _lblOwnerId.Name = "lblOwnerId";

        _lblSupport.AutoSize = false;
        _lblSupport.Dock = DockStyle.Fill;
        _lblSupport.Font = Theme.CaptionFont;
        _lblSupport.ForeColor = Theme.MutedText;
        _lblSupport.Margin = new Padding(0);
        _lblSupport.Text = "Need to update your details? Contact the clinic so we can keep your account current.";
        _lblSupport.TextAlign = ContentAlignment.BottomLeft;
        _lblSupport.UseMnemonic = false;
        _lblSupport.Name = "lblSupport";

        _contactCard.BackColor = Theme.CardBackground;
        _contactCard.BorderColor = Theme.Border;
        _contactCard.BorderWidth = 1;
        _contactCard.CornerRadius = 12;
        _contactCard.Controls.Add(_contactLayout);
        _contactCard.Dock = DockStyle.Fill;
        _contactCard.Margin = new Padding(0);
        _contactCard.Padding = new Padding(20);
        _contactCard.Size = new Size(588, 546);
        _contactCard.Name = "cardContact";

        _contactLayout.BackColor = Theme.CardBackground;
        _contactLayout.ColumnCount = 2;
        _contactLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        _contactLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Label contactTitle = CreateSectionTitle();
        _contactLayout.Controls.Add(contactTitle, 0, 0);
        _contactLayout.SetColumnSpan(contactTitle, 2);
        _contactLayout.Controls.Add(CreateCaption("First name"), 0, 1);
        _contactLayout.Controls.Add(CreateValueLabel(_lblFirstNameValue), 1, 1);
        _contactLayout.Controls.Add(CreateCaption("Last name"), 0, 2);
        _contactLayout.Controls.Add(CreateValueLabel(_lblLastNameValue), 1, 2);
        _contactLayout.Controls.Add(CreateCaption("Phone"), 0, 3);
        _contactLayout.Controls.Add(CreateValueLabel(_lblPhoneValue), 1, 3);
        _contactLayout.Controls.Add(CreateCaption("Email"), 0, 4);
        _contactLayout.Controls.Add(CreateValueLabel(_lblContactEmailValue), 1, 4);
        _contactLayout.Controls.Add(CreateCaption("Address"), 0, 5);
        _contactLayout.Controls.Add(CreateValueLabel(_lblAddressValue, 68), 1, 5);
        _contactLayout.Controls.Add(_lblContactNote, 0, 6);
        _contactLayout.SetColumnSpan(_lblContactNote, 2);
        _contactLayout.Dock = DockStyle.Fill;
        _contactLayout.Margin = new Padding(0);
        _contactLayout.RowCount = 7;
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _contactLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _contactLayout.Size = new Size(548, 506);
        _contactLayout.Name = "contactLayout";

        _lblContactNote.AutoSize = false;
        _lblContactNote.Dock = DockStyle.Fill;
        _lblContactNote.Font = Theme.CaptionFont;
        _lblContactNote.ForeColor = Theme.MutedText;
        _lblContactNote.Margin = new Padding(0, 18, 0, 0);
        _lblContactNote.Text = "This page is read-only. Contact the clinic to update your contact information.";
        _lblContactNote.TextAlign = ContentAlignment.BottomLeft;
        _lblContactNote.UseMnemonic = false;
        _lblContactNote.Name = "lblContactNote";

        Controls.Add(_root);
    }

    private static Label CreateSectionTitle() => new()
    {
        AutoSize = true,
        Font = Theme.SectionTitleFont,
        ForeColor = Theme.Text,
        Margin = new Padding(0, 0, 0, 18),
        Text = "Contact information",
        UseMnemonic = false,
        Name = "lblContactTitle"
    };

    private static Label CreateCaption(string text) => new()
    {
        Anchor = AnchorStyles.Left,
        AutoSize = true,
        Font = Theme.CaptionFont,
        ForeColor = Theme.MutedText,
        Margin = new Padding(0, 0, 12, 16),
        Text = text,
        UseMnemonic = false,
        Name = $"lbl{text.Replace(" ", string.Empty)}Caption"
    };

    private static Label CreateValueLabel(Label label, int height = 22) => ConfigureValueLabel(label, height);

    private static Label ConfigureValueLabel(Label label, int height)
    {
        label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        label.AutoEllipsis = false;
        label.Font = Theme.BodyFont;
        label.ForeColor = Theme.Text;
        label.Height = height;
        label.Margin = new Padding(0, 0, 0, 12);
        label.Text = "—";
        label.TextAlign = ContentAlignment.TopLeft;
        label.UseMnemonic = false;
        return label;
    }

    private async void ClientProfileControl_Load(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private async void btnRefresh_Click(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private async Task LoadDataAsync()
    {
        SetBusy(true, "Refreshing...");

        try
        {
            Profile profile = await SupabaseService.Instance.GetCurrentProfileAsync();
            Owner? owner = null;

            if (Session.IsClientRole(profile.Role))
                owner = await SupabaseService.Instance.GetCurrentOwnerAsync();

            Session.SetSession(profile, owner);
            Bind(profile, owner);

            _lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · Your account and contact information.";
            _lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch
        {
            Bind(Session.Current, Session.CurrentOwner);
            _lblSubtitle.Text = "Showing cached profile. Use Refresh to try again.";
            _lblSubtitle.ForeColor = Theme.Danger;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void Bind(Profile? profile, Owner? owner)
    {
        string name = string.IsNullOrWhiteSpace(profile?.FullName)
            ? string.IsNullOrWhiteSpace(owner?.FullName) ? "Client" : owner!.FullName
            : profile!.FullName;

        _lblProfileName.Text = name;
        _lblAvatar.Text = Initials(name);
        _roleChip.Status = string.Equals(profile?.Role, "admin", StringComparison.OrdinalIgnoreCase)
            ? "Admin"
            : "Client";

        _lblEmail.Text = Value(owner?.Email);
        _lblUserId.Text = profile?.UserId.ToString() ?? "—";
        _lblOwnerId.Text = owner?.OwnerId.ToString() ?? "—";

        _lblFirstNameValue.Text = Value(owner?.FirstName);
        _lblLastNameValue.Text = Value(owner?.LastName);
        _lblPhoneValue.Text = Value(owner?.Phone);
        _lblContactEmailValue.Text = Value(owner?.Email);
        _lblAddressValue.Text = Value(owner?.Address);
    }

    private static string Initials(string name)
    {
        string[] parts = name
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
            return "?";
        if (parts.Length == 1)
            return parts[0][..1].ToUpperInvariant();

        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }

    private static string Value(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();

    private void SetBusy(bool busy, string? message = null)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        _btnRefresh.Enabled = !busy;
        _btnRefresh.Text = busy ? "Loading..." : "Refresh";

        if (!string.IsNullOrWhiteSpace(message))
        {
            _lblSubtitle.Text = message;
            _lblSubtitle.ForeColor = Theme.MutedText;
        }
    }
}
