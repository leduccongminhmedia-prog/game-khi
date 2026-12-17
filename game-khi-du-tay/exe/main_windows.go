//go:build windows

// The Deadly Monkey cho Windows: một cửa sổ dùng Microsoft Edge WebView2 (có sẵn trong Windows 10/11).
package main

import (
	"os"
	"os/exec"
	"path/filepath"
	"unsafe"

	"github.com/jchv/go-webview2"
	"golang.org/x/sys/windows"
)

var (
	user32          = windows.NewLazySystemDLL("user32.dll")
	pGetWindowLong  = user32.NewProc("GetWindowLongPtrW")
	pSetWindowLong  = user32.NewProc("SetWindowLongPtrW")
	pGetPlacement   = user32.NewProc("GetWindowPlacement")
	pSetPlacement   = user32.NewProc("SetWindowPlacement")
	pMonitorFromWnd = user32.NewProc("MonitorFromWindow")
	pGetMonitorInfo = user32.NewProc("GetMonitorInfoW")
	pSetWindowPos   = user32.NewProc("SetWindowPos")
	pShowWindow     = user32.NewProc("ShowWindow")
	pMessageBox     = user32.NewProc("MessageBoxW")
)

type rect struct{ L, T, R, B int32 }
type monitorInfo struct {
	Size          uint32
	Monitor, Work rect
	Flags         uint32
}
type placement struct {
	Length, Flags, ShowCmd uint32
	MinX, MinY, MaxX, MaxY int32
	Normal                 rect
}

const (
	gwlStyle      = ^uintptr(15) // -16
	wsOverlapped  = 0x00CF0000
	swpFrame      = 0x0020 | 0x0200 | 0x0004 // FRAMECHANGED | NOOWNERZORDER | NOZORDER
	swpRestore    = 0x0020 | 0x0200 | 0x0004 | 0x0002 | 0x0001
	swMaximize    = 3
	mbIconWarning = 0x30
)

var saved placement

func toggleFullscreen(hwnd uintptr) {
	style, _, _ := pGetWindowLong.Call(hwnd, gwlStyle)
	if style&wsOverlapped != 0 {
		saved.Length = uint32(unsafe.Sizeof(saved))
		pGetPlacement.Call(hwnd, uintptr(unsafe.Pointer(&saved)))
		mon, _, _ := pMonitorFromWnd.Call(hwnd, 1)
		mi := monitorInfo{Size: uint32(unsafe.Sizeof(monitorInfo{}))}
		pGetMonitorInfo.Call(mon, uintptr(unsafe.Pointer(&mi)))
		pSetWindowLong.Call(hwnd, gwlStyle, style&^wsOverlapped)
		m := mi.Monitor
		pSetWindowPos.Call(hwnd, 0, uintptr(m.L), uintptr(m.T), uintptr(m.R-m.L), uintptr(m.B-m.T), swpFrame)
	} else {
		pSetWindowLong.Call(hwnd, gwlStyle, style|wsOverlapped)
		pSetPlacement.Call(hwnd, uintptr(unsafe.Pointer(&saved)))
		pSetWindowPos.Call(hwnd, 0, 0, 0, 0, 0, swpRestore)
	}
}

func msgBox(text string) {
	t, _ := windows.UTF16PtrFromString(text)
	c, _ := windows.UTF16PtrFromString("The Deadly Monkey")
	pMessageBox.Call(0, uintptr(unsafe.Pointer(t)), uintptr(unsafe.Pointer(c)), mbIconWarning)
}

func main() {
	url, err := startServer()
	if err != nil {
		msgBox("Không mở được game: " + err.Error())
		return
	}
	data := filepath.Join(os.Getenv("LOCALAPPDATA"), "KhiDuTay")
	if os.Getenv("LOCALAPPDATA") == "" {
		data = filepath.Join(exeDir(), "KhiDuTay.data")
	}
	w := webview2.NewWithOptions(webview2.WebViewOptions{
		Debug:     os.Getenv("KHIDUTAY_DEBUG") != "",
		AutoFocus: true,
		DataPath:  data,
		WindowOptions: webview2.WindowOptions{
			Title:  "The Deadly Monkey",
			IconId: 1, // biểu tượng nhúng trong rsrc_windows_amd64.syso
			Width:  1280,
			Height: 760,
			Center: true,
		},
	})
	if w == nil {
		// máy thiếu WebView2: mở bằng trình duyệt mặc định
		exec.Command("rundll32", "url.dll,FileProtocolHandler", url).Start()
		msgBox("Máy này chưa có Microsoft Edge WebView2 nên game mở trong trình duyệt.\n\nChơi xong thì bấm OK ở hộp này để tắt game.\n\nMuốn chơi trong cửa sổ riêng, hãy cài WebView2 Runtime miễn phí của Microsoft rồi mở lại.")
		return
	}
	defer w.Destroy()
	hwnd := uintptr(w.Window())
	w.Bind("quitGame", func() { w.Dispatch(func() { w.Terminate() }) })
	w.Bind("toggleFullscreen", func() { w.Dispatch(func() { toggleFullscreen(hwnd) }) })
	pShowWindow.Call(hwnd, swMaximize)
	w.Navigate(url)
	w.Run()
}
