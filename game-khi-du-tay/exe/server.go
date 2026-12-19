// Máy chủ nhỏ chạy trong máy (127.0.0.1) để phục vụ game và thư mục models cạnh tệp .exe
package main

import (
	"embed"
	"io/fs"
	"net"
	"net/http"
	"os"
	"path/filepath"
)

//go:embed web
var webFS embed.FS

func noCache(h http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("Cache-Control", "no-store")
		h.ServeHTTP(w, r)
	})
}

func exeDir() string {
	p, err := os.Executable()
	if err != nil {
		return "."
	}
	if r, err := filepath.EvalSymlinks(p); err == nil {
		p = r
	}
	return filepath.Dir(p)
}

// startServer trả về địa chỉ trang game. Cổng cố định để điểm lưu (chuối, lông khỉ) không bị mất giữa các lần mở.
func startServer() (string, error) {
	sub, err := fs.Sub(webFS, "web")
	if err != nil {
		return "", err
	}
	mux := http.NewServeMux()
	models := filepath.Join(exeDir(), "models")
	mux.Handle("/models/", http.StripPrefix("/models/", noCache(http.FileServer(http.Dir(models)))))
	// server.txt cạnh tệp .exe: địa chỉ máy chủ online (ws:// hoặc wss://)
	mux.HandleFunc("/server.txt", func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("Cache-Control", "no-store")
		w.Header().Set("Content-Type", "text/plain; charset=utf-8")
		http.ServeFile(w, r, filepath.Join(exeDir(), "server.txt"))
	})
	mux.Handle("/", noCache(http.FileServer(http.FS(sub))))
	ln, err := net.Listen("tcp", "127.0.0.1:47123")
	if err != nil {
		ln, err = net.Listen("tcp", "127.0.0.1:0")
		if err != nil {
			return "", err
		}
	}
	go http.Serve(ln, mux)
	return "http://" + ln.Addr().String() + "/", nil
}
