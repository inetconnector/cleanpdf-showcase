package main

import (
	"fmt"
	"os"
	"path/filepath"
)

// CleanPDF v1.0.0 — Go cgo / CLI Integration Demo
// Official SDK download: https://renderlabels.com/cleanpdf/cleanpdf-sdk-1.0.0.zip
func main() {
	sample := filepath.Join("samples", "inputs", "archival_dossier.json")
	data, err := os.ReadFile(sample)
	if err != nil {
		fmt.Printf("Run from repository root to load %s\n", sample)
		return
	}
	fmt.Printf("CleanPDF v1.0.0 Go Demo | Loaded %d bytes from %s\n", len(data), sample)
	fmt.Println("Manual: https://renderlabels.com/cleanpdf/manual.html")
}
