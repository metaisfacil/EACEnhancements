using System;
using System.Collections.Generic;

namespace AudioDataPlugIn
{
    internal static class DeferredClickReplayTests
    {
        private static readonly IntPtr Dialog = new IntPtr(0x1234);
        private static readonly IntPtr Child = new IntPtr(0x5678);

        private static int Main()
        {
            // Minimize click: press and release on the button become one
            // WM_SYSCOMMAND.  Unrelated messages keep their place.
            AssertReplay(
                "minimize click",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                    Msg(NativeMethods.WM_NCMOUSEMOVE, Dialog, NativeMethods.HTMINBUTTON, EnhancementRuntime.PackPoint(101, 20)),
                    Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTMINBUTTON, 101, 21),
                    Msg(NativeMethods.WM_COMMAND, Dialog, 7, IntPtr.Zero)),
                AllAvailable(),
                1,
                SysCommand(Dialog, NativeMethods.SC_MINIMIZE, EnhancementRuntime.PackPoint(100, 20)),
                Msg(NativeMethods.WM_NCMOUSEMOVE, Dialog, NativeMethods.HTMINBUTTON, EnhancementRuntime.PackPoint(101, 20)),
                Msg(NativeMethods.WM_COMMAND, Dialog, 7, IntPtr.Zero));

            // An unavailable button does nothing, as it would in Windows.
            AssertReplay(
                "disabled minimize",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                    Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTMINBUTTON, 100, 20)),
                delegate { return 0u; },
                1);

            // Released off the button: the click is cancelled.
            AssertReplay(
                "minimize released elsewhere",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                    Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTCAPTION, 40, 20)),
                AllAvailable(),
                1);

            // Still held when the command finished: repost the press so the
            // real release, which arrives after capture is set, completes it.
            AssertReplay(
                "minimize still held",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                    Msg(NativeMethods.WM_NCMOUSEMOVE, Dialog, NativeMethods.HTMINBUTTON, EnhancementRuntime.PackPoint(101, 20))),
                AllAvailable(),
                0,
                Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                Msg(NativeMethods.WM_NCMOUSEMOVE, Dialog, NativeMethods.HTMINBUTTON, EnhancementRuntime.PackPoint(101, 20)));

            // Double clicks on close and minimize collapse into one command.
            AssertReplay(
                "close double click",
                DoubleClick(Dialog, NativeMethods.HTCLOSE),
                AllAvailable(),
                2,
                SysCommand(Dialog, NativeMethods.SC_CLOSE, EnhancementRuntime.PackPoint(120, 20)));

            // Maximize toggles once per click, using the replay's zoom state.
            bool zoomed = false;
            AssertReplay(
                "maximize double click",
                DoubleClick(Dialog, NativeMethods.HTMAXBUTTON),
                delegate(IntPtr hwnd, int hitTest)
                {
                    uint command = zoomed ? NativeMethods.SC_RESTORE : NativeMethods.SC_MAXIMIZE;
                    zoomed = !zoomed;
                    return command;
                },
                2,
                SysCommand(Dialog, NativeMethods.SC_MAXIMIZE, EnhancementRuntime.PackPoint(120, 20)),
                SysCommand(Dialog, NativeMethods.SC_RESTORE, EnhancementRuntime.PackPoint(120, 20)));

            // The window icon opens the system menu; double-clicking it closes.
            AssertReplay(
                "system menu click",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTSYSMENU, 120, 20),
                    Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTSYSMENU, 120, 20)),
                AllAvailable(),
                1,
                SysCommand(Dialog, NativeMethods.SC_KEYMENU, new IntPtr(' ')));
            AssertReplay(
                "system menu double click",
                DoubleClick(Dialog, NativeMethods.HTSYSMENU),
                AllAvailable(),
                2,
                SysCommand(Dialog, NativeMethods.SC_CLOSE, EnhancementRuntime.PackPoint(120, 20)));

            // Any other non-client press keeps its tracking loop, which a
            // client-area release posted right after it ends.
            List<NativeMethods.MSG> scroll = List(
                Nc(NativeMethods.WM_NCLBUTTONDOWN, Child, NativeMethods.HTVSCROLL, 300, 200),
                Msg(NativeMethods.WM_CHAR, Dialog, 'a', IntPtr.Zero),
                Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTCAPTION, 310, 205));
            NativeMethods.MSG clientRelease = Msg(
                NativeMethods.WM_LBUTTONUP,
                Child,
                0,
                EnhancementRuntime.PackPoint(10, 5));
            List<NativeMethods.MSG> scrollReplay = AssertReplay(
                "scroll bar click",
                scroll,
                AllAvailable(),
                1,
                scroll[0],
                clientRelease,
                scroll[1]);
            // Held again by a later command, the rewritten pair is unchanged.
            AssertReplay(
                "scroll bar click held twice",
                scrollReplay,
                AllAvailable(),
                0,
                scroll[0],
                clientRelease,
                scroll[1]);

            // A client release uses its message point, not its own lParam.
            NativeMethods.MSG childRelease = Msg(
                NativeMethods.WM_LBUTTONUP,
                Dialog,
                0,
                EnhancementRuntime.PackPoint(1, 1));
            childRelease.pt.X = 310;
            childRelease.pt.Y = 205;
            AssertReplay(
                "caption click released in a client area",
                List(
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Child, NativeMethods.HTCAPTION, 300, 200),
                    childRelease),
                AllAvailable(),
                1,
                Nc(NativeMethods.WM_NCLBUTTONDOWN, Child, NativeMethods.HTCAPTION, 300, 200),
                clientRelease);

            // A non-client right click becomes the WM_CONTEXTMENU Windows
            // would send at the release point.
            AssertReplay(
                "caption right click",
                List(
                    Nc(NativeMethods.WM_NCRBUTTONDOWN, Dialog, NativeMethods.HTCAPTION, 60, 20),
                    Nc(NativeMethods.WM_NCRBUTTONUP, Dialog, NativeMethods.HTCAPTION, 61, 21)),
                AllAvailable(),
                1,
                Msg(NativeMethods.WM_CONTEXTMENU, Dialog, Dialog.ToInt32(), EnhancementRuntime.PackPoint(61, 21)));

            // Buttons pair separately, and a second press of the same button
            // before any release leaves the first one unpaired.
            AssertReplay(
                "interleaved buttons",
                List(
                    Nc(NativeMethods.WM_NCRBUTTONDOWN, Dialog, NativeMethods.HTCAPTION, 60, 20),
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                    Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTCLOSE, 120, 20),
                    Nc(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTCLOSE, 120, 20),
                    Nc(NativeMethods.WM_NCRBUTTONUP, Dialog, NativeMethods.HTCAPTION, 60, 20)),
                AllAvailable(),
                2,
                Msg(NativeMethods.WM_CONTEXTMENU, Dialog, Dialog.ToInt32(), EnhancementRuntime.PackPoint(60, 20)),
                Nc(NativeMethods.WM_NCLBUTTONDOWN, Dialog, NativeMethods.HTMINBUTTON, 100, 20),
                SysCommand(Dialog, NativeMethods.SC_CLOSE, EnhancementRuntime.PackPoint(120, 20)));

            // Client-area input and other messages are untouched.
            List<NativeMethods.MSG> plain = List(
                Msg(0x0201, Child, 1, EnhancementRuntime.PackPoint(3, 4)),
                Msg(NativeMethods.WM_LBUTTONUP, Child, 0, EnhancementRuntime.PackPoint(3, 4)),
                Msg(NativeMethods.WM_NCLBUTTONUP, Dialog, NativeMethods.HTCAPTION, EnhancementRuntime.PackPoint(5, 6)),
                Msg(NativeMethods.WM_SYSCOMMAND, Dialog, (int)NativeMethods.SC_MINIMIZE, IntPtr.Zero));
            AssertReplay("plain messages", plain, AllAvailable(), 0, plain.ToArray());

            // Screen coordinates left of or above the primary monitor are negative.
            IntPtr negative = EnhancementRuntime.PackPoint(-5, -300);
            if ((short)(negative.ToInt64() & 0xFFFF) != -5 ||
                (short)((negative.ToInt64() >> 16) & 0xFFFF) != -300)
            {
                throw new Exception("PackPoint lost a negative coordinate.");
            }

            Console.WriteLine("Deferred click replay tests passed.");
            return 0;
        }

        private static Func<IntPtr, int, uint> AllAvailable()
        {
            return delegate(IntPtr hwnd, int hitTest)
            {
                return EnhancementRuntimeCommandFor(hitTest);
            };
        }

        private static uint EnhancementRuntimeCommandFor(int hitTest)
        {
            switch (hitTest)
            {
            case NativeMethods.HTMINBUTTON: return NativeMethods.SC_MINIMIZE;
            case NativeMethods.HTMAXBUTTON: return NativeMethods.SC_MAXIMIZE;
            case NativeMethods.HTCLOSE: return NativeMethods.SC_CLOSE;
            case NativeMethods.HTHELP: return NativeMethods.SC_CONTEXTHELP;
            case NativeMethods.HTSYSMENU: return NativeMethods.SC_KEYMENU;
            default: throw new Exception("Resolver asked about hit test " + hitTest + ".");
            }
        }

        // Converts a screen point to the test child's client area: origin (300, 200).
        private static IntPtr FakeScreenToClient(IntPtr hwnd, NativeMethods.POINT point)
        {
            if (hwnd != Child)
                throw new Exception("Release converted for an unexpected window.");
            return EnhancementRuntime.PackPoint(point.X - 300, point.Y - 200);
        }

        private static List<NativeMethods.MSG> DoubleClick(IntPtr hwnd, int hitTest)
        {
            return List(
                Nc(NativeMethods.WM_NCLBUTTONDOWN, hwnd, hitTest, 120, 20),
                Nc(NativeMethods.WM_NCLBUTTONUP, hwnd, hitTest, 120, 20),
                Nc(NativeMethods.WM_NCLBUTTONDBLCLK, hwnd, hitTest, 120, 20),
                Nc(NativeMethods.WM_NCLBUTTONUP, hwnd, hitTest, 120, 20));
        }

        private static List<NativeMethods.MSG> AssertReplay(
            string name,
            List<NativeMethods.MSG> input,
            Func<IntPtr, int, uint> resolver,
            int expectedRewrites,
            params NativeMethods.MSG[] expected)
        {
            int rewrites;
            List<NativeMethods.MSG> actual =
                EnhancementRuntime.PrepareDeferredClicksForReplay(
                    input,
                    resolver,
                    FakeScreenToClient,
                    out rewrites);
            if (rewrites != expectedRewrites)
            {
                throw new Exception(
                    name + ": expected " + expectedRewrites + " rewrite(s), got " +
                    rewrites + ".");
            }
            if (actual.Count != expected.Length)
            {
                throw new Exception(
                    name + ": expected " + expected.Length + " message(s), got " +
                    actual.Count + ": " + Describe(actual) + ".");
            }
            for (int i = 0; i < expected.Length; i++)
            {
                if (actual[i].hwnd != expected[i].hwnd ||
                    actual[i].message != expected[i].message ||
                    actual[i].wParam != expected[i].wParam ||
                    actual[i].lParam != expected[i].lParam)
                {
                    throw new Exception(
                        name + ": message " + i + " was " + Describe(actual) + ".");
                }
            }
            return actual;
        }

        private static string Describe(List<NativeMethods.MSG> messages)
        {
            List<string> parts = new List<string>();
            foreach (NativeMethods.MSG message in messages)
            {
                parts.Add(
                    "0x" + message.message.ToString("X") + "(hwnd 0x" +
                    message.hwnd.ToInt64().ToString("X") + ", w 0x" +
                    message.wParam.ToInt64().ToString("X") + ", l 0x" +
                    message.lParam.ToInt64().ToString("X") + ")");
            }
            return String.Join(", ", parts.ToArray());
        }

        private static List<NativeMethods.MSG> List(params NativeMethods.MSG[] messages)
        {
            return new List<NativeMethods.MSG>(messages);
        }

        private static NativeMethods.MSG Nc(uint message, IntPtr hwnd, int hitTest, int x, int y)
        {
            NativeMethods.MSG result = Msg(message, hwnd, hitTest, EnhancementRuntime.PackPoint(x, y));
            result.pt.X = x;
            result.pt.Y = y;
            return result;
        }

        private static NativeMethods.MSG SysCommand(IntPtr hwnd, uint command, IntPtr lParam)
        {
            return Msg(NativeMethods.WM_SYSCOMMAND, hwnd, (int)command, lParam);
        }

        private static NativeMethods.MSG Msg(uint message, IntPtr hwnd, int wParam, IntPtr lParam)
        {
            NativeMethods.MSG result = new NativeMethods.MSG();
            result.hwnd = hwnd;
            result.message = message;
            result.wParam = new IntPtr(wParam);
            result.lParam = lParam;
            return result;
        }
    }
}
