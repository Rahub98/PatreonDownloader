
using Android.App;
using Android.OS;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;

namespace PatreonDownloader.Android;

[Activity(
    Label = "PatreonDownloader",
    MainLauncher = true,
    Exported = true,
    Theme = "@android:style/Theme.Material.Light.NoActionBar"
)]
public class MainActivity : Activity
{
    int backgroundColor = Color.Rgb(246, 247, 251);
    int accentColor = Color.Rgb(245, 91, 91);

    LinearLayout root;

    GradientDrawable Rounded(int color, int radius)
    {
        var shape = new GradientDrawable();
        shape.SetColor(color);
        shape.SetCornerRadius(radius);
        return shape;
    }

    TextView Text(string value, float size, bool bold = false)
    {
        var text = new TextView(this);
        text.Text = value;
        text.TextSize = size;
        text.SetTextColor(Color.Rgb(35, 38, 48));
        if (bold) text.SetTypeface(null, TypefaceStyle.Bold);
        return text;
    }

    public override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        root = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical
        };

        root.SetPadding(28, 35, 28, 20);
        root.SetBackgroundColor(backgroundColor);

        var scroll = new ScrollView(this);
        scroll.AddView(root);

        SetContentView(scroll);

        root.AddView(Text("PatreonDownloader", 27, true));

        var subtitle = Text(
            "Your personal content downloader",
            14
        );
        subtitle.SetTextColor(Color.Gray);
        root.AddView(subtitle);

        AddSpace(30);

        var status = Text("ACCOUNT STATUS", 12, true);
        status.SetTextColor(Color.Gray);
        root.AddView(status);

        var accountCard = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical
        };
        accountCard.SetPadding(20, 20, 20, 20);
        accountCard.Background = Rounded(Color.White, 28);

        accountCard.AddView(Text("Patreon account", 18, true));
        accountCard.AddView(Text(
            "Not connected",
            14
        ));

        AddSpace(12);

        var login = new Button(this)
        {
            Text = "Connect Patreon"
        };
        login.SetBackground(Rounded(accentColor, 22));
        login.SetTextColor(Color.White);
        accountCard.AddView(login);

        login.Click += (s, e) =>
        {
            new AlertDialog.Builder(this)
                .SetTitle("Patreon authorization")
                .SetMessage(
                    "The secure WebView authorization will be added in the next development step."
                )
                .SetPositiveButton("OK", (a, b) => { })
                .Show();
        };

        root.AddView(accountCard);

        AddSpace(28);

        root.AddView(Text("New download", 21, true));

        AddSpace(12);

        var url = new EditText(this)
        {
            Hint = "Paste Patreon creator URL"
        };
        url.SetSingleLine(true);
        url.Background = Rounded(Color.White, 18);
        url.SetPadding(18, 15, 18, 15);
        root.AddView(url);

        AddSpace(12);

        var download = new Button(this)
        {
            Text = "Start download"
        };
        download.SetBackground(Rounded(accentColor, 22));
        download.SetTextColor(Color.White);

        download.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(url.Text))
            {
                Toast.MakeText(
                    this,
                    "Enter a Patreon URL first",
                    ToastLength.Short
                ).Show();
                return;
            }

            Toast.MakeText(
                this,
                "Download engine is not connected yet",
                ToastLength.Long
            ).Show();
        };

        root.AddView(download);

        AddSpace(30);

        root.AddView(Text("Recent activity", 21, true));

        AddSpace(10);

        root.AddView(Text(
            "No downloads yet",
            15
        ));
    }

    void AddSpace(int height)
    {
        root.AddView(new View(this), new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            height
        ));
    }
}
