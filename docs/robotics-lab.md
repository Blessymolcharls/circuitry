# Robotics laboratory guide

The 14 experiments below guide future work. Phase 1 only provides project information through the CLI. All lab features in this table are proposals. The technology column names candidate tools and interfaces for each exercise. It does not certify a board, sensor, driver, ROS distribution or simulator.

| No. | Experiment | Proposed learning activity | Technologies to confirm | Limits and checks |
| --- | --- | --- | --- | --- |
| 1 | Arduino IDE, LEDs, LCDs and Serial Monitor | Trace an output change from a sketch to an LED state, LCD message and serial log in Embedded Systems Lab. | Arduino IDE, board profile, GPIO, LCD interface and serial protocol. | Confirm pin mapping, display controller and library. A virtual state cannot verify wiring or electrical ratings. |
| 2 | Arduino IR and ultrasonic sensors | Plot proximity readings alongside echo times. Use the Toolbox to compare measured and estimated distances. | GPIO, timers, IR output type and ultrasonic module protocol. | Reflectivity, orientation, timeouts and environmental conditions affect results. Treat a missing echo separately from zero distance. |
| 3 | Arduino DC motor speed and direction | Compare commanded direction and PWM duty cycle with measured shaft speed in Robotics Lab. | PWM, a suitable motor driver, supply and speed measurement method. | Driver behavior, load and friction matter. Duty cycle alone cannot determine speed. |
| 4 | Arduino servo rotation | Compare requested angle, pulse width and observed angle. | Timing output, servo library and model-specific calibration. | Pulse range, travel limits, torque and response time vary. A command does not establish position. |
| 5 | Raspberry Pi I/O | Match header positions to pin names and inspect input and output changes. | Confirmed Pi model, pinout, OS and supported GPIO library. | Header numbering and logical pin IDs can differ. Check the selected board documentation before hands-on work. |
| 6 | Mobile robot assembly | Annotate motor positions, wheel radii, axle spacing and the robot coordinate frame. | Chassis measurements, actuator layout and a selected drive model. | A geometry sketch cannot establish fit, traction or structural strength. Confirm the drive layout first. |
| 7 | Arduino BLE networking | Inspect advertisements, services and characteristic notifications in Hardware Lab. | BLE-capable board or module, GATT profile, host adapter and OS permissions. | Agree on roles and payload format. Delivery timing and radio range depend on the environment. |
| 8 | ROS publishers, subscribers, services, clients and bag files | Use external Python or C++ nodes, observe their graph, then record, replay and inspect selected messages in ROS Studio. | Compatible ROS 2 distribution, `rclpy` or `rclcpp`, interface definitions and `rosbag2`. | Match the lab's ROS version, message types, storage plugins and quality-of-service settings. Playback may use a different clock. |
| 9 | LiDAR localization with ROS | Overlay scans, map and estimated pose in a common coordinate frame. | ROS, LiDAR messages, transforms, map and an external localization package. | A scan display cannot estimate pose on its own. Check frame alignment, timestamps and the reference trajectory. |
| 10 | Raspberry Pi weather station | Plot timestamped environmental readings with units and identify missing samples. | Confirmed sensors, supported Pi drivers, appropriate bus such as I²C or SPI and logging. | Calibration, placement and sampling frequency affect comparisons. Record the units for each channel. |
| 11 | IR line follower | Replay left and right IR readings and compare steering decisions with the intended track. | Sensor arrangement, threshold calibration, control loop and drive model. | Lighting, surface contrast and delay can change behavior. Validate a recorded trace before judging control quality. |
| 12 | ESP32-CAM image recognition | Compare a captured frame with an external model's predicted class and confidence. | Confirmed camera module, supported firmware, image transport and inference runtime. | Check memory, resolution and model requirements. A preview does not establish recognition accuracy. |
| 13 | Obstacle avoidance while moving to a point | Compare a goal-seeking route with one using distance measurements to avoid obstacles. | Range observations, pose estimate, controller and a simulated environment. | Sensor coverage, update delay and stopping distance limit performance. A simulated run cannot establish physical safety. |
| 14 | TurtleBot navigation in ROS | Inspect the goal, planned path, occupancy grid and simulated trajectory together. | Confirmed TurtleBot model, matching ROS, simulator such as Gazebo and a navigation stack such as Nav2. | Verify package and world compatibility. Simulated motion may differ from real motion. |

## A suggested learning sequence

1. **Observe I/O.** Begin with experiments 1, 2 and 5. Label each value with its source, units and capture time.
2. **Relate commands to motion.** Use experiments 3, 4 and 6 to separate actuator commands, measurements and geometry. Connect these ideas in experiments 11 and 13.
3. **Interpret shared data.** Experiments 7, 8, 10 and 12 introduce data formats, transport and recording. Experiments 9 and 14 add coordinate frames and navigation.

For a future ultrasonic exercise, a simple estimate is `distance = speed of sound × echo time / 2`. The pulse travels to the target and back. Use consistent units and document the assumed sound speed. Compare the estimate with a known distance, retain timeouts as missing readings and discuss the residual error. This is a teaching example only.

Start with a documented example or recorded data where possible. Confirm the exact hardware and software versions before proposing a live integration. Uploading firmware or activating physical hardware requires explicit approval.
