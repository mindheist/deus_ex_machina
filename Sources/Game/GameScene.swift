import SpriteKit

final class GameScene: SKScene {
    var currentChapter: Int = 1

    override func didMove(to view: SKView) {
        backgroundColor = .black

        let titleLabel = SKLabelNode(fontNamed: "Menlo-Bold")
        titleLabel.text = "Dues Ex Machina"
        titleLabel.fontSize = 38
        titleLabel.position = CGPoint(x: size.width / 2, y: size.height / 2 + 20)
        titleLabel.fontColor = .white
        addChild(titleLabel)

        let chapterLabel = SKLabelNode(fontNamed: "Menlo")
        chapterLabel.text = "Chapter \(currentChapter)"
        chapterLabel.fontSize = 20
        chapterLabel.position = CGPoint(x: size.width / 2, y: size.height / 2 - 24)
        chapterLabel.fontColor = .lightGray
        addChild(chapterLabel)
    }
}
