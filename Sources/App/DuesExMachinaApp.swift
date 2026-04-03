import SwiftUI
import GameCore

@main
struct DuesExMachinaApp: App {
    @State private var gameState = GameState()

    var body: some Scene {
        WindowGroup {
            GameContainerView(gameState: $gameState)
        }
    }
}
