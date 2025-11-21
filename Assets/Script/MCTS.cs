namespace MCST_Connect_4;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MCTS : MonoBehaviour
{
    // Probably a double array, may or may not already exist
    public List<GameObject> state {get; set;}
    public MCTS parent {get; set;}
    // Not entirely sure on this
    public string action {get; set;}
    public int currentPlayer {get; set;}
    public List<MCTS> children;
    public int visits = 0;
    public int wins = 0;
    // List of all actions from get action function
    public List<GameObject> untriedActions = getActions(state);

    private List<GameObject> getActions(List<GameObject> state) {
        List<GameObject> actions;
        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numColumns; col++)
            {
                if (state.GetTile(col, row).GetComponent<FillRed>().rLighted == 0 && state.GetTile(col, row).GetComponent<FillRed>().lLighted == 0)
                {
                    actions.Add(col, row);
                }
            }
        }
        return actions;
    }

    private bool isFullyExpanded()
    {
        if (untriedActions.Count == 0)
        {
            return true;
        }
        return false;
    }

    private bool gameOngoing(List<GameObject> state)
    {
        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numColumns; col++)
            {
                if (state.checkWinState(col, row) != 0)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private int gameState(List<GameObject> state)
    {
        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numColumns; col++)
            {
                if (state.checkWinState(col, row) != 0)
                {
                    return state.checkWinState(col, row);
                }
            }
        }
        return 0;
    }

    private List<GameObject> search(List<GameObject> state, int iterations) { // Not completely sure on what return type should be, iterations can just be 1000 or something
        var rootNode = new MCTS {
            state = state,
            parent = null,
            action = null,
            currentPlayer = 1
        };

        for (int i = 0; i < iterations; i++) {

            var node = selection(rootNode);

            if (gameOngoing(node.state) == true) { // If game ongoing
                expand(node);
            }

            double result = rollout(node);

            backpropogate(node, result);
        }

         var result = rootNode.children.OrderByDescending(child => child.visits).FirstOrDefault();

        return result[0].state;
    }

// Function for step 1 of 4 selection. Needs to check if game is still ongoing, otherwise should work.
    private MCTS selection(MCTS startingNode) {
        var node = startingNode;

        while (node.children.Count != 0 && gameOngoing(node.state) == true) {
            node = bestNode(node); 
        }

        return node;
    }

// This function finds the best child node, I think everything here should work fine
    private MCTS bestNode(MCTS node) {
        double bestScore = -10000; // Should initialize to -infinity but doesn't really matter
        MCTS bestNode = null;
        foreach (var child in node.Children) {
            double value = (child.wins / child.visits) + 1.4 * Math.Sqrt(Math.Log(node.visits) / child.visits);

            if (value > bestScore) {
                bestScore = value;
                nestNode = child;
            }
        }

        return bestNode;
    }

// Function for step 2 of 4 expansion. This function adds a new child node to the node chosen by the selection process. This node will be from where simulation starts.
// Needs a lot of state stuff to be functional as well as determining the current player, which may need its own function, but I'm not sure
    private MCTS expand(MCTS node) {
        action = untriedActions[untriedActions.Count - 1];
        untriedActions.RemoveAt(untriedActions.Count - 1);

        List<GameObject> state = node.state;

        int player = node.currentPlayer;

        // Perform action as current player in the copy of the state

        int currentPlayer = 0;
        if (player == 0)
        {
            currentPlayer = 1;
        }
        else
        {
            currentPlayer = 0;
        }

        MCTS child = new MCTS {
            state = state,
            parent = node,
            action = action,
            currentPlayer = currentPlayer
        };

        return child;
    }

// Function for step 3 of 4 rollout. This function simulates from the expanded to node until the game ends and afterwards returns a 0 for loss, 0.5 for draw, and 1 for a win
// As with expand this mainly needs state stuff to be implemented to work, it also needs current player and game end / winner determining functions
    private double rollout(MCTS node) {
        List<GameObject> state = node.state;
        int player = node.currentPlayer;

        while (True) {
            winner = state.gameState;
            if (winner == 2) { // If the winner is the current player (the bot)
                return 1;
            }
            else if (winner == 0) { // If there is no winner yet
                var actions = getActions(state);
                if (actions == 0) { // Probably not equals 0, just if there is no possible actions
                    return 0.5;
                }

                var move = actions[new Random().Next(actions.Count)];
                // Perform move as current player in the copy of the state
                if (player == 0)
                {
                    player = 1;
                }
                else
                {
                    player = 0;
                }
            }
            else { // If the winner is the other player
                return 0;
            }
        } 
    }

// Function for step 4 of 4 backpropogation. This functions starts from the ending node and goes back up the tree to the starting node, updating the stats as it goes
    private void backpropogate(MCTS node, double result) {
        node.visits += 1;
        node.wins += result;
        if (node.parent) { // Recursively call this function until no more parents (might affect root node?)
            backpropogate(node.parent, result);
        }
    }
}
