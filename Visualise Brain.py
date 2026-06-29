import json
import numpy as np
import matplotlib.pyplot as plt

# --- CONFIGURATION ---
JSON_FILE_PATH = "BestBrains_Benchmark1.json"  # Path to your JSON file
SPECIES_INDEX = 2                  # 1 for Deer, 2 for Wolves
ELITE_INDEX = 0                    # 0 is the absolute top-performing brain of that generation

# Human-readable labels for your 23 Input Nodes - Currently Configured only to Deer
INPUT_LABELS = [
    "Energy Stored", "Food Stored", "Water Satisfaction", "Mating Timer",
    "Direction to Water", "Distance to Water",
    "Ray 1: Hit Distance","Ray 1: Relationship",
    "Ray 2: Hit Distance", "Ray 2: Relationship",
    "Ray 3: Hit Distance", "Ray 3: Relationship",
    "Ray 4: Hit Distance", "Ray 4: Relationship",
    "Ray 5: Hit Distance", "Ray 5: Relationship",
    "Ray 6: Hit Distance", "Ray 6: Relationship",
    "Ray 7: Hit Distance", "Ray 7: Relationship",
    "Is Taking Damage?", "Last Move was Successful?",
    "Last Choice was Successful?"]

# Human-readable labels for your 6 Output Nodes
OUTPUT_LABELS = [
    "Accelerate", "Torque", 
    "Drink", "Attack", 
    "Eat", "Reproduce"
]

def load_network_data(file_path, species_idx, elite_idx):
    with open(file_path, 'r') as f:
        data = json.load(f)
    
    species = data["speciesSaves"][species_idx]
    brain = species["eliteBrains"][elite_idx]
    fitness = brain["fitness"]
    
    layers_data = []
    for layer in brain["layers"]:
        in_nodes = layer["inNodes"]
        out_nodes = layer["outNodes"]
        
        # Reshape the unrolled C# flat array back into a 2D Matrix [In, Out]
        weights_flat = np.array(layer["weightsFlattened"])
        weights_matrix = weights_flat.reshape((in_nodes, out_nodes))
        biases = np.array(layer["biases"])
        
        layers_data.append({
            "weights": weights_matrix,
            "biases": biases,
            "in_nodes": in_nodes,
            "out_nodes": out_nodes
        })
        
    return layers_data, fitness, species["speciesID"]

def draw_neural_network(layers_data, fitness, species_id):
    fig, ax = plt.subplots(figsize=(15, 10))
    ax.axis('off')
    
    # Establish Layer Coordinates X position
    num_layers = len(layers_data) + 1
    layer_x_positions = np.linspace(0.1, 0.9, num_layers)
    
    # Construct node vertical counts
    layer_node_counts = [layers_data[0]["in_nodes"]] + [l["out_nodes"] for l in layers_data]
    
    # Save node positions for draw paths
    all_node_positions = []
    
    # 1. Plot Nodes
    for l_idx, num_nodes in enumerate(layer_node_counts):
        x = layer_x_positions[l_idx]
        y_positions = np.linspace(0.05, 0.95, num_nodes)
        all_node_positions.append(y_positions)
        
        for n_idx, y in enumerate(y_positions):
            # Base node circle
            color = 'lightblue' if l_idx == 0 else ('lightgreen' if l_idx == num_layers-1 else 'orange')
            circle = plt.Circle((x, y), 0.012, color=color, zorder=4, ec='black', lw=1)
            ax.add_patch(circle)
            
            # Layer Specific Text Alignments/Labels
            if l_idx == 0 and n_idx < len(INPUT_LABELS):
                ax.text(x - 0.015, y, f"{INPUT_LABELS[n_idx]} [{n_idx}]", ha='right', va='center', fontsize=8)
            elif l_idx == num_layers - 1 and n_idx < len(OUTPUT_LABELS):
                # Fetch output bias if applicable
                bias_val = layers_data[-1]["biases"][n_idx]
                ax.text(x + 0.015, y, f"{OUTPUT_LABELS[n_idx]} (b: {bias_val:.2f})", ha='left', va='center', fontsize=9, weight='bold')
            elif l_idx > 0 and l_idx < num_layers - 1:
                # Hidden Nodes Bias text tracking
                h_bias = layers_data[l_idx-1]["biases"][n_idx]
                ax.text(x, y + 0.015, f"b: {h_bias:.1f}", ha='center', va='bottom', fontsize=7, color='gray')

    # 2. Plot Connection Weights
    for l_idx, layer in enumerate(layers_data):
        x_left = layer_x_positions[l_idx]
        x_right = layer_x_positions[l_idx + 1]
        
        weights = layer["weights"]
        max_abs_weight = np.max(np.abs(weights)) if np.max(np.abs(weights)) > 0 else 1.0
        
        for i in range(layer["in_nodes"]):
            for j in range(layer["out_nodes"]):
                w_val = weights[i, j]
                
                # Dynamic width styling based on absolute connection strength
                line_width = (abs(w_val) / max_abs_weight) * 2.5
                
                if line_width < 0.1:  # Skip invisible/dead synapses
                    continue
                    
                # Excitatory (Positive) = Green, Inhibitory (Negative) = Red
                edge_color = 'green' if w_val > 0 else 'red'
                alpha_val = min(0.1 + (abs(w_val) / max_abs_weight) * 0.7, 0.8)
                
                ax.plot([x_left, x_right], 
                        [all_node_positions[l_idx][i], all_node_positions[l_idx + 1][j]], 
                        color=edge_color, 
                        linewidth=line_width, 
                        alpha=alpha_val, 
                        zorder=2)

    plt.title(f"Species {species_id} - Top Elite Brain Visualization\nFitness: {fitness:,.2f}", fontsize=14, weight='bold', pad=20)
    plt.tight_layout()
    
    # Save chart output and display pop-up
    output_filename = f"species_{species_id}_neural_net.png"
    plt.savefig(output_filename, dpi=300, bbox_inches='tight')
    print(f"✔ Visualization successfully compiled and exported to '{output_filename}'")
    plt.show()

if __name__ == "__main__":
    try:
        network_layers, fitness_score, spec_id = load_network_data(JSON_FILE_PATH, SPECIES_INDEX - 1, ELITE_INDEX)
        draw_neural_network(network_layers, fitness_score, spec_id)
    except FileNotFoundError:
        print(f"Error: Could not find '{JSON_FILE_PATH}'. Please ensure it is in the same directory as this script.")
    except Exception as e:
        print(f"An unexpected error occurred during processing: {e}")
