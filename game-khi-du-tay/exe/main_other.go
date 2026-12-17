//go:build !windows

// Bản để thử trên Linux/macOS: chỉ chạy máy chủ và in địa chỉ.
package main

import "fmt"

func main() {
	url, err := startServer()
	if err != nil {
		panic(err)
	}
	fmt.Println(url)
	select {}
}
