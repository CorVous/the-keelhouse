from direct import glide, enqueue, take

if __name__ == "__main__":
    camera = glide([-7, 3.75, -6, 0, 1.4, 0, 51], -1.4, 0, 0, -18, 1)
    enqueue("print", [take("poster", camera, line=2, rail=(1125, 1125),
                           ride=True, light=1510, frames=1)])
