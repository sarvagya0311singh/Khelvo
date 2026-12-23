// Turns every SVG in this folder into a sharp PNG in the folder above.
// Run on a Mac from this folder:  swift export.swift
import AppKit

let size = 512
let here = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
for file in try FileManager.default.contentsOfDirectory(at: here, includingPropertiesForKeys: nil)
    where file.pathExtension == "svg" {
    let picture = NSImage(contentsOf: file)!
    let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: size, pixelsHigh: size, bitsPerSample: 8,
        samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: bitmap)
    picture.draw(in: NSRect(x: 0, y: 0, width: size, height: size))
    NSGraphicsContext.current!.flushGraphics()
    let name = file.deletingPathExtension().lastPathComponent + ".png"
    try bitmap.representation(using: .png, properties: [:])!
        .write(to: here.deletingLastPathComponent().appendingPathComponent(name))
}
