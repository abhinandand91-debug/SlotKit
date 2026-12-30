// Turns every SVG file in the first folder into a PNG file in the second folder (macOS only).
// "symbols--bell.svg" becomes "symbols/bell.png".
import AppKit

let source = CommandLine.arguments[1]
let target = CommandLine.arguments[2]
for name in try FileManager.default.contentsOfDirectory(atPath: source).sorted() where name.hasSuffix(".svg")
{
    guard let image = NSImage(contentsOfFile: source + "/" + name) else
    {
        fatalError("Cannot read " + name)
    }
    let width = Int(image.size.width)
    let height = Int(image.size.height)
    let bitmap = NSBitmapImageRep(
        bitmapDataPlanes: nil, pixelsWide: width, pixelsHigh: height, bitsPerSample: 8, samplesPerPixel: 4,
        hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: bitmap)
    image.draw(in: NSRect(x: 0, y: 0, width: width, height: height))
    let output = target + "/" + name.replacingOccurrences(of: "--", with: "/").replacingOccurrences(of: ".svg", with: ".png")
    try bitmap.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: output))
}
