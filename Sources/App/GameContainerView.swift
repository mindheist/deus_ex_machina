import SwiftUI
import SpriteKit
import GameCore

struct GameContainerView: View {
    @Binding var gameState: GameState

    private var scene: SKScene {
        let scene = GameScene(size: UIScreen.main.bounds.size)
        scene.scaleMode = .resizeFill
        scene.currentChapter = gameState.chapter
        return scene
    }

    var body: some View {
        SpriteView(scene: scene)
            .ignoresSafeArea()
    }
}
