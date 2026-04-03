import XCTest
@testable import GameCore

final class GameStateTests: XCTestCase {
    func testAdvanceChapterIncrementsValue() {
        var state = GameState(chapter: 1, score: 0)
        state.advanceChapter()
        XCTAssertEqual(state.chapter, 2)
    }

    func testAddScoreIgnoresNegativePoints() {
        var state = GameState(chapter: 1, score: 10)
        state.addScore(-5)
        XCTAssertEqual(state.score, 10)
    }
}
